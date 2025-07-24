using System.Collections.Generic;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

public class ConversionDataFinder : MonoScript
{
    
    // Edit this script such that it returns a List of ObjectVectArrayTuples
    // Each of these Tuples should hold a reference to a GameObject, that holds the Spline data that is supposed to get converted
    // As well as the spline data in the splineData VectorArray
    
    public struct ObjectF3ArrTuple
    {
        private readonly GameObject _splineDataContainer;
        private float3[] _splineData;
        public ObjectF3ArrTuple(GameObject splineDataContainer, Vector3[] splineData)
        {
            this._splineDataContainer = splineDataContainer;
            this._splineData = HelperFunctions.Vector3ArrToFloat3Arr(splineData);
        }
        public ObjectF3ArrTuple(GameObject splineDataContainer, float3[] splineData)
        {
            this._splineDataContainer = splineDataContainer;
            this._splineData = splineData;
        }

        public float3[] GetSplineData() => this._splineData;
        public GameObject GetSplineDataContainer() => this._splineDataContainer;
        public void SetSplineData(float3[] newData) => this._splineData = newData;
        
        public void SetSplineData(Vector3[] newData) =>
            this._splineData = HelperFunctions.Vector3ArrToFloat3Arr(newData);
    }

    public static List<ObjectF3ArrTuple> FindConversionData()
    {
        List<ObjectF3ArrTuple> result = new List<ObjectF3ArrTuple>();

        //Your code here
        
        return result;
    }
    
    
}