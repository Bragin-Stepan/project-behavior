using UnityEngine;

public class SpriteRotator : MonoBehaviour
{
    private void LateUpdate()
    {
        transform.rotation = Quaternion.Euler(Vector3.zero);
    }
}

// "Rotator" Выполняет свою функцию на все 10/10

// Жду ивенты...