using UnityEngine;

public struct Enemy_Data 
{
    public float Damage; // урон Enemy_Base
    public float MoveSpeed; // значение для вычисления Velocity, на него нельзя воздействовать
    public int MaxHealth; // максимальное значение, никак не участвует в расчётах
    public int Health; // текущее значение, именно оно участвует во всех расчётах
    
}
