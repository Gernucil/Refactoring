using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Переносит скиннинг (деформацию меша костями) с CPU на GPU через Compute Shader.
/// Требует: GPUSkinning.compute, исходный Mesh, Material и массив костей.
/// </summary>
public class GPUSkinnedRenderer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ComputeShader _skinningShader;
    [SerializeField] private Mesh _mesh;
    [SerializeField] private Material _material;
    [SerializeField] private Transform[] _bones;
    [SerializeField] private SkinnedMeshRenderer _sourceSMR;

    [Header("Settings")]
    [SerializeField] private int _layer = 0;
    [SerializeField] private ShadowCastingMode _shadowCasting = ShadowCastingMode.On;
    [SerializeField] private bool _receiveShadows = true;

    // GPU буферы
    private ComputeBuffer _boneMatricesBuffer;
    private ComputeBuffer _vertexBuffer;
    private ComputeBuffer _boneWeightsBuffer;
    private ComputeBuffer _boneIndicesBuffer;
    private ComputeBuffer _outputBuffer;

    // Кэш для избежания аллокаций в LateUpdate
    private Matrix4x4[] _boneMatricesCache;
    private int _kernelIndex;
    private uint _threadGroupSize;
    private bool _isInitialized;

    private void Awake()
    {
        if (_sourceSMR != null)
            _sourceSMR.enabled = false; // Отключаем CPU-скиннинг

        if (!ValidateReferences()) return;
        InitializeBuffers();
        _isInitialized = true;
    }

    private bool ValidateReferences()
    {
        if (_skinningShader == null)
        {
            Debug.LogError($"[GPUSkinnedRenderer] ComputeShader not assigned on {gameObject.name}");
            return false;
        }

        if (_mesh == null)
        {
            Debug.LogError($"[GPUSkinnedRenderer] Mesh not assigned on {gameObject.name}");
            return false;
        }

        if (_material == null)
        {
            Debug.LogError($"[GPUSkinnedRenderer] Material not assigned on {gameObject.name}");
            return false;
        }

        if (!SystemInfo.supportsComputeShaders)
        {
            Debug.LogError("[GPUSkinnedRenderer] Compute Shaders not supported on this platform");
            return false;
        }

        // Автоматическое получение костей из SkinnedMeshRenderer
        if ((_bones == null || _bones.Length == 0) && _sourceSMR != null)
        {
            _bones = _sourceSMR.bones;
        }

        if (_bones == null || _bones.Length == 0)
        {
            Debug.LogError($"[GPUSkinnedRenderer] Bones array is empty on {gameObject.name}. " +
                           "Assign bones manually or provide a Source SMR.");
            return false;
        }

        return true;
    }

    private void InitializeBuffers()
    {


        _kernelIndex = _skinningShader.FindKernel("CSMain");
        _skinningShader.GetKernelThreadGroupSizes(_kernelIndex, out _threadGroupSize, out _, out _);

        int vertexCount = _mesh.vertexCount;
        int boneCount = _bones.Length;

        _outputBuffer = new ComputeBuffer(vertexCount, sizeof(float) * 4);
        _skinningShader.SetBuffer(_kernelIndex, "_Output", _outputBuffer);

        // Буфер матриц костей (float4x4 = 64 байта)
        _boneMatricesBuffer = new ComputeBuffer(boneCount, sizeof(float) * 16);
        _boneMatricesCache = new Matrix4x4[boneCount];

        // Исходные вершины (float4 = 16 байт)
        _vertexBuffer = new ComputeBuffer(vertexCount, sizeof(float) * 4);
        _vertexBuffer.SetData(GetVerticesAsFloat4());

        // Веса костей (float4 = 16 байт)
        _boneWeightsBuffer = new ComputeBuffer(vertexCount, sizeof(float) * 4);
        _boneWeightsBuffer.SetData(GetBoneWeightsAsFloat4());

        // Индексы костей (int4 = 16 байт)
        _boneIndicesBuffer = new ComputeBuffer(vertexCount,
            System.Runtime.InteropServices.Marshal.SizeOf<BoneIndices>());
        _boneIndicesBuffer.SetData(GetBoneIndices());

        // Привязываем буферы к шейдеру (один раз при инициализации)
        _skinningShader.SetBuffer(_kernelIndex, "_BoneMatrices", _boneMatricesBuffer);
        _skinningShader.SetBuffer(_kernelIndex, "_Vertices", _vertexBuffer);
        _skinningShader.SetBuffer(_kernelIndex, "_BoneWeights", _boneWeightsBuffer);
        _skinningShader.SetBuffer(_kernelIndex, "_BoneIndices", _boneIndicesBuffer);
        _skinningShader.SetInt("_VertexCount", vertexCount);
    }

    private void LateUpdate()
    {
        if (!_isInitialized) return;

        // 1. Собираем матрицы костей
        CollectBoneMatrices();
        _boneMatricesBuffer.SetData(_boneMatricesCache);

        // 2. Запускаем скиннинг на GPU
        int threadGroups = Mathf.CeilToInt((float)_mesh.vertexCount / _threadGroupSize);
        _skinningShader.Dispatch(_kernelIndex, threadGroups, 1, 1);

        // 3. Передаём деформированные вершины в материал
        _material.SetBuffer("_DeformedVertices", _outputBuffer);

        // 4. Рендерим оригинальный меш (топология/индексы берутся из него,
        //    а позиции вершин читаются из _DeformedVertices в шейдере)
        Graphics.DrawMesh(
        _mesh,
        transform.localToWorldMatrix,
        _material,
        _layer);
    }

    private void CollectBoneMatrices()
    {
        for (int i = 0; i < _bones.Length; i++)
        {
            _boneMatricesCache[i] = _bones[i] != null
                ? _bones[i].localToWorldMatrix * _mesh.bindposes[i]
                : Matrix4x4.identity;
        }
    }

    #region Mesh Data Extraction

    private Vector4[] GetVerticesAsFloat4()
    {
        var vertices = _mesh.vertices;
        var result = new Vector4[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
            result[i] = new Vector4(vertices[i].x, vertices[i].y, vertices[i].z, 1f);
        return result;
    }

    private Vector4[] GetBoneWeightsAsFloat4()
    {
        var weights = _mesh.boneWeights;
        var result = new Vector4[weights.Length];
        for (int i = 0; i < weights.Length; i++)
            result[i] = new Vector4(
                weights[i].weight0,
                weights[i].weight1,
                weights[i].weight2,
                weights[i].weight3);
        return result;
    }

    private BoneIndices[] GetBoneIndices()
    {
        var weights = _mesh.boneWeights;
        var result = new BoneIndices[weights.Length];
        for (int i = 0; i < weights.Length; i++)
            result[i] = new BoneIndices(
                weights[i].boneIndex0,
                weights[i].boneIndex1,
                weights[i].boneIndex2,
                weights[i].boneIndex3);
        return result;
    }

    #endregion

    private void OnDestroy()
    {
        _boneMatricesBuffer?.Release();
        _vertexBuffer?.Release();
        _boneWeightsBuffer?.Release();
        _boneIndicesBuffer?.Release();
        _outputBuffer?.Release();
        _outputBuffer = null;

        _boneMatricesBuffer = null;
        _vertexBuffer = null;
        _boneWeightsBuffer = null;
        _boneIndicesBuffer = null;

        _isInitialized = false;
    }
}