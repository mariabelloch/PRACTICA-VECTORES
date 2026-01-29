using UnityEngine;

public class Vector3D : MonoBehaviour
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public float Z { get; private set; }

    
    public void Algo()
    {
        X = 0;
        Y = 0;
        Z = 0;
    }

  
    public void Algo(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
