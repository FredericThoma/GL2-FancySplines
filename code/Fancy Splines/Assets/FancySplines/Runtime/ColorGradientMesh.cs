using UnityEditor;
using UnityEngine;

//[RequireComponent(typeof(TestExtrude))]
[ExecuteInEditMode]
public class ColorGradientMesh : MonoBehaviour
{ 
    public enum Mode 
    {
        Blend = 0,
        Fixed = 1,
        PingPong = 2
    };

    public Mode mode;
    public Color colorA;
    public Color colorB;
    public int repeatCount;
    private MeshRenderer _meshRenderer;
    private int _idColorA;
    private int _idColorB;
    private int _idRepeatCount;
    private int _idGradientMode;
    [HideInInspector]
    private Material _material;
    private Shader _shader;
    
    
    private void OnEnable()
    {
        AssetDatabase.Refresh();
        _meshRenderer = this.GetComponent<MeshRenderer>();
        _shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/FancySplines/Assets/Shaders/ColorGradientShader.shader");
         _material = new Material(_shader);
         _meshRenderer.material = _material;
         _idColorA = Shader.PropertyToID("_ColorA");
         _idColorB = Shader.PropertyToID("_ColorB");
         _idRepeatCount = Shader.PropertyToID("_RepeatCount");
         _idGradientMode = Shader.PropertyToID("_GradientMode");



    }

    // Update is called once per frame
    void Update()
    {
        _material.SetColor(_idColorA, colorA);
        _material.SetColor(_idColorB, colorB);
        _material.SetInt(_idGradientMode, (int)mode);
        _material.SetInt(_idRepeatCount, repeatCount);
       
    }
}
