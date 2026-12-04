using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential)]
public struct BoneIndices
{
    public int x;
    public int y;
    public int z;
    public int w;

    public BoneIndices(int x, int y, int z, int w)
    {
        this.x = x;
        this.y = y;
        this.z = z;
        this.w = w;
    }
}
