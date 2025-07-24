using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public static class HelperFunctions
{
    public static float RemapFloat (float value, float from1, float to1, float from2, float to2) => (value - from1) / (to1 - from1) * (to2 - from2) + from2;


    public static float3[] Vector3ArrToFloat3Arr(Vector3[] vector3s)
    {
        float3[] result = new float3[vector3s.Length];
        for (int i = 0; i < vector3s.Length; i++)
        {
            result[i] = (float3) vector3s[i];
        }
        return result;
    }
    
    public static float3[] SampleCCR(float3[] ccrData)
    {
        var pointCount = ccrData.Length;
        var segmentCount = pointCount - 3;
        const float alpha = 0;
        var result = new List<float3>();

        for (int i = 0; i < segmentCount; i++)
        {
            CatmullRomCurve curve = new CatmullRomCurve( ccrData[i], ccrData[i+1], ccrData[i+2], ccrData[i+3], alpha);
            result.Add(curve.GetPoint(0));
            result.Add(curve.GetPoint(0.75f));
            if (i == segmentCount - 1)
            {
                result.Add(curve.GetPoint(1f));
            }

        }

        return result.ToArray();
    }
    
    
    public struct CatmullRomCurve {

        public Vector3 p0, p1, p2, p3;
        public float alpha;

        public CatmullRomCurve( Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float alpha ) {
            ( this.p0, this.p1, this.p2, this.p3 ) = ( p0, p1, p2, p3 );
            this.alpha = alpha;
        }

        // Evaluates a point at the given t-value from 0 to 1
        public Vector3 GetPoint( float t ) {
            // calculate knots
            const float k0 = 0;
            float k1 = GetKnotInterval( p0, p1 );
            float k2 = GetKnotInterval( p1, p2 ) + k1;
            float k3 = GetKnotInterval( p2, p3 ) + k2;

            // evaluate the point
            float u = Mathf.LerpUnclamped( k1, k2, t );
            Vector3 A1 = Remap( k0, k1, p0, p1, u );
            Vector3 A2 = Remap( k1, k2, p1, p2, u );
            Vector3 A3 = Remap( k2, k3, p2, p3, u );
            Vector3 B1 = Remap( k0, k2, A1, A2, u );
            Vector3 B2 = Remap( k1, k3, A2, A3, u );
            return Remap( k1, k2, B1, B2, u );
        }

        static Vector3 Remap( float a, float b, Vector3 c, Vector3 d, float u ) {
            return Vector3.LerpUnclamped( c, d, ( u - a ) / ( b - a ) );
        }

        float GetKnotInterval( Vector3 a, Vector3 b ) {
            return Mathf.Pow( Vector3.SqrMagnitude( a - b ), 0.5f * alpha );
        }

    }
    
    
}

