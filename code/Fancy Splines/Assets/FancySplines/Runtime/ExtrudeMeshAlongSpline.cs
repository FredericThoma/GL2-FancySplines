using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor;
using static HelperFunctions;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UI;


[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[ExecuteInEditMode]

public class ExtrudeMeshAlongSpline : MonoBehaviour
{
    [Range(0.01f, 2)] public float radius = 0.25f;
    [Range(3, 64)] public int circleSegmentCount = 24;
    [Range(4, 200)] public int segmentCount = 24;
    
    private float _radius = 0.25f;
    private float _length;
    private int _circleSegmentCount = 24;
    private int _segmentCount = 25;
    private bool _initialUpdateOnPlayMode = false;
    private const float TWO_PI = Mathf.PI * 2f;
    private Spline _spline;
    private MeshFilter _meshFilter;

    public void Update()
    {
        UpdateMeshParameters();
        if (Application.IsPlaying(this) && _initialUpdateOnPlayMode == false)
        {
            _initialUpdateOnPlayMode = true;
            ForceUpdate();
        }
    }
    
    public void OnEnable()
    {
        _spline = GetComponent<SplineContainer>().Spline;
        _meshFilter = this.GetComponent<MeshFilter>();
        
        _radius = radius;
        _segmentCount = segmentCount;
        _circleSegmentCount = circleSegmentCount;
        _length = _spline.GetLength();
        _meshFilter.sharedMesh = GenerateMeshAlongPath();
        
    }
    

    private void UpdateMeshParameters()
    {
        if (radius == _radius && _circleSegmentCount == circleSegmentCount && _segmentCount == segmentCount)
        {
            return;
        }
        else
        {
            _spline = GetComponent<SplineContainer>().Spline;
            _meshFilter = this.GetComponent<MeshFilter>();
            _radius = radius;
            _segmentCount = segmentCount;
            _circleSegmentCount = circleSegmentCount;
            _meshFilter.sharedMesh = GenerateMeshAlongPath();
            _length = _spline.GetLength();
        }
    }

    
    public struct OrientedPoint3D
    {
        private readonly Vector3 _position;
        private Quaternion _rotation;
        private readonly Vector2 _uv;
        private readonly float _distPercent;
        private readonly Vector3 _normal;
        private int _triIndex;

        public OrientedPoint3D(Vector3 position, Quaternion rotation, Vector2 uv,float distPercent, Vector3 normal, int triIndex)
        {
            this._position = position;
            this._rotation = rotation;
            this._uv = uv;
            this._distPercent = distPercent;
            this._normal = normal;
            this._triIndex = triIndex;
        }

        public Vector3 GetPosition() => this._position;
        public Vector2 GetUV() => this._uv;
        public Vector3 GetNormal() => this._normal;

        public float GetDistPercent() => this._distPercent;
    }

    

    public Mesh GenerateMeshAlongPath()
    {
        List<OrientedPoint3D> orientedPoints = GenerateOrientedPoints();
        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normals = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<Vector2> distPercentages = new List<Vector2>();
        List<int> triangleIndices = new List<int>();

        foreach (OrientedPoint3D orientedPoint3D in orientedPoints)
        {
            vertices.Add(orientedPoint3D.GetPosition());
            uvs.Add(orientedPoint3D.GetUV());
            distPercentages.Add(new Vector2(orientedPoint3D.GetDistPercent(), 0));
            normals.Add(orientedPoint3D.GetNormal());
        }
        triangleIndices.AddRange(GetCylinderFaceTriangles(0));
        triangleIndices.AddRange(GetCylinderFaceTriangles(orientedPoints.Count - _circleSegmentCount - 1));
        
        for (int i = 1; i < _segmentCount; i++)
        {
            int startIndexThisCircle = i * (_circleSegmentCount + 1);
            
            for (int j = 0; j < _circleSegmentCount; j++)
            {
                int index1 = startIndexThisCircle + 1 + j;
                int index2 = startIndexThisCircle + _circleSegmentCount + 2 + j;
                int index3 = startIndexThisCircle + _circleSegmentCount + 2 + ((j+1) % _circleSegmentCount);

                triangleIndices.Add(index3);
                triangleIndices.Add(index2);
                triangleIndices.Add(index1);

                index1 = index3;
                index2 = startIndexThisCircle + 1 + ((j+1) % _circleSegmentCount);
                index3 = startIndexThisCircle + 1 + j;
                
                
                triangleIndices.Add(index3);
                triangleIndices.Add(index2);
                triangleIndices.Add(index1);
            }
        }
        
        
        
        Mesh mesh = new Mesh();
        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangleIndices, 0 , true);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetUVs(1, distPercentages);
        return mesh;
    }
    
    public List<int> GetCylinderFaceTriangles(int rootIndex)
    {
        List<int> triangles = new List<int>();
        if (rootIndex != 0)
        {
            for (int i = 0; i < _circleSegmentCount; i++)
            {
                triangles.Add(rootIndex);
                int i2 = rootIndex + i + 1;
                int i3 = (i + 1) % _circleSegmentCount + 1 + rootIndex;
                triangles.Add(i2);
                triangles.Add(i3);
            }
        }
        else
        {
            for (int i = 0; i < _circleSegmentCount - 1; i++)
            {
                triangles.Add((rootIndex + i + 2));
                triangles.Add(rootIndex + i + 1);
                triangles.Add(rootIndex);
            }
            
            triangles.Add(rootIndex + 1);
            triangles.Add(rootIndex + _circleSegmentCount);
            triangles.Add(rootIndex);
        }
        return triangles;
    }
    private List<OrientedPoint3D> GenerateOrientedPoints()
    {
        List<OrientedPoint3D> orientedPoints = new List<OrientedPoint3D>();
        Vector3 position = _spline.EvaluatePosition((0));
        Quaternion rotation= EvaluateRotation(_spline, 0);
        float distance = 0f;
        int rootIndex = 0;
        orientedPoints.AddRange(GenerateCylinderFaceOPs(position, rotation, distance, rootIndex));
        for (int segment = 0; segment < _segmentCount; segment++)
        {
            float t = segment / ((float)_segmentCount-1);
            distance = t;
            rootIndex = _circleSegmentCount + 1 + segment * _circleSegmentCount;
            position = _spline.EvaluatePosition((distance));
            
            rotation = EvaluateRotation(_spline, distance);
            orientedPoints.AddRange(GenerateCircleOPs(position, rotation, distance, rootIndex));

        }
        orientedPoints.AddRange(GenerateCylinderFaceOPs(position, rotation, distance, rootIndex + _circleSegmentCount));
        return orientedPoints;
    }
    
    public List<OrientedPoint3D> GenerateCircleOPs(Vector3 position, Quaternion rotation, float distance, int rootIndex)
    {
        List<OrientedPoint3D> circleOPs = new List<OrientedPoint3D>();
        Vector3 normal;
        float deltaT = TWO_PI / _circleSegmentCount;
        float circleSegmentLength = Mathf.Sqrt(2 * (_radius * _radius) - (2 * _radius * _radius * Mathf.Cos(deltaT)));
        float cSc = (float) _circleSegmentCount; // Make sure to have float division
        for (int i = 0; i < _circleSegmentCount + 1; i++)
        {
            float t = i / cSc;
            float angRad = t * TWO_PI;
            float x = Mathf.Cos(angRad);
            float y = Mathf.Sin(angRad);
            float v = RemapFloat(distance * _length, 0, _length, 0, 1); //Not sure if necessary
            float u = Mathf.Abs(((float) i / _circleSegmentCount - 0.5f));
            Vector2 uv = new Vector2(u, v * _length / (_circleSegmentCount * circleSegmentLength));
            Vector2 point2D = new Vector2(x * _radius, y * _radius);
            Vector3 point3D = position + rotation * point2D;
            normal = (point3D - position).normalized;
            int triIndex = rootIndex + i + 1;
            circleOPs.Add(new OrientedPoint3D(point3D, rotation, uv, distance, normal, triIndex));
        }
        return circleOPs;
    }
    
    public List<OrientedPoint3D> GenerateCylinderFaceOPs(Vector3 position, Quaternion rotation, float distance, int rootIndex)
    {
        List<OrientedPoint3D> circleOPs = new List<OrientedPoint3D>();
        Vector3 normal = (Vector3)_spline.EvaluateTangent(distance);
        normal = normal.normalized;
        float distPercent = 0;
        if (rootIndex == 0)
        {
            normal *= -1;
            
        }
        OrientedPoint3D rootOP = new OrientedPoint3D(position, rotation, new Vector2(0.5f, 0.5f),distPercent, normal, rootIndex);
        circleOPs.Add(rootOP);
        float cSc = (float) _circleSegmentCount; // Make sure to have float division
        for (int i = 0; i < _circleSegmentCount; i++)
        {
            float t = i / cSc;
            float angRad = t * TWO_PI;
            float x = Mathf.Cos(angRad);
            float y = Mathf.Sin(angRad);
            Vector2 point2D = new Vector2(x * _radius, y * _radius);
            Vector3 point3D = position + rotation * point2D;
            Vector2 uv = new Vector2(RemapFloat(x, -1, 1, 0, 1), RemapFloat(y, -1, 1, 0, 1));
            int triIndex = rootIndex + i + 1;
            circleOPs.Add(new OrientedPoint3D(point3D, rotation, uv, distPercent, normal, triIndex));
        }
        return circleOPs;
    }

    public void ForceUpdate()
    {
        _spline = this.GetOrAddComponent<SplineContainer>().Spline;
        UpdateMeshParameters();
        GenerateMeshAlongPath();
    }
    
    public static Quaternion EvaluateRotation(Spline spline, float t)
    {
        var forward = spline.EvaluateTangent(t);
        return Quaternion.LookRotation(forward, Vector3.up);

    }
    
    
    
}
