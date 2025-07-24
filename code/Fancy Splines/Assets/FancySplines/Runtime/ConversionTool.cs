using System.Collections.Generic;
using System.Globalization;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Splines;


public class ConversionTool : MonoBehaviour
{

    private ConversionToolEditor.CurveTypeEnum _curveTypeEnum = ConversionToolEditor.CurveTypeEnum.CatmullRom;
    public string dataString;
    public SplineContainer sCont;
    public List<BezierKnot> knots;
   
    


    public List<ConversionDataFinder.ObjectF3ArrTuple> fromString(string data)
    {
        string[] temp = data.Split('[');
        List<ConversionDataFinder.ObjectF3ArrTuple> result = new List<ConversionDataFinder.ObjectF3ArrTuple>();
        for (int i = 1; i < temp.Length; i++)
        {
            string[] temp2 = temp[i].Split("\n");
            
            string oIDOrName = temp2[0].Replace("]", "").Trim();
            
            GameObject gObject = GameObject.Find(oIDOrName);
            List<Vector3> positions = new List<Vector3>();
            for (int j = 1; j < temp2.Length; j++)
            {
                if (temp2[j].Length != 0)
                {
                    string[] floats = temp2[j].Replace(")", "").Replace("(", "").Split(',');
                    Vector3 position = new Vector3(float.Parse(floats[0], CultureInfo.InvariantCulture.NumberFormat),
                        float.Parse(floats[1], CultureInfo.InvariantCulture.NumberFormat),
                        float.Parse(floats[2], CultureInfo.InvariantCulture.NumberFormat));
                    positions.Add(position);
                }
                
            }
            result.Add(new ConversionDataFinder.ObjectF3ArrTuple(gObject, positions.ToArray()));
        }
        
        return result;
    }

    public void Convert()
    {
        AssetDatabase.Refresh();
        var data = ConversionDataFinder.FindConversionData();
        if (data.Count == 0)
        {
            data = fromString(dataString);
        }
        foreach (var objectVectArrTuple in data)
        {
            GameObject splineContainerObject = objectVectArrTuple.GetSplineDataContainer();
            if (_curveTypeEnum == ConversionToolEditor.CurveTypeEnum.CentripetalCatmullRom)
            {
                objectVectArrTuple.SetSplineData(HelperFunctions.SampleCCR(objectVectArrTuple.GetSplineData()));
            }
            var positions = objectVectArrTuple.GetSplineData();
            SplineContainer container = splineContainerObject.GetOrAddComponent<SplineContainer>();
            container.Spline.Clear();
            container.Spline = UnityEngine.Splines.SplineFactory.CreateLinear(positions);
            container.Spline.EditType = SplineType.Linear;
            splineContainerObject.GetOrAddComponent<ExtrudeMeshAlongSpline>().ForceUpdate();
            splineContainerObject.GetComponent<MeshRenderer>().material = AssetDatabase.LoadAssetAtPath<Material>("Assets/FancySplines/Assets/Materials/M_TEST_Teal.mat");
        }
        

    }

    
    

    public void setCurveType(ConversionToolEditor.CurveTypeEnum cT)
    {
        this._curveTypeEnum = cT;
    }
    
}
