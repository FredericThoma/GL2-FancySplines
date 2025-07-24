This Scene showcases the Conversion Tool.

In the Scene hierarchy you can Find a GameObject with the ConversionTool attached.

There are two main ways to convert existing data:

1. Edit the script to implement your own logic on how to find the future spline containers as well as their corresponding data.
The ConvertWithScript Prefabs holds some gameobjects with a "Spline" tag, as well as a way to access their spline data. Take a look at ExampleEditedScript.txt to see an example of how one can use this script-template.

2. Add a list of GameObject and their corresponding data. Make sure to get the format correct. An example can bee seen in the ExampleDataList.txt file.
The ConvertWithList Prefab holds some GameObjects with a serialized name.
	
In play mode you can fly around with the camera to take a closer look at the result of the conversion, Press 'esc' to regain control of your mouse. Initially the generated Splines are in Linear Mode, change it to Catmull-Rom Mode and update the ExtrudeMesh Component to get smooth splines instead.


