# Fancy Splines - Handbook

## Setup

#### Option A: Import as Package

1. Open a new or Existing Unity Project (Universal Render Pipeline)
2. Install Dependencies: Unity Packages "Splines" and "Mathematics"
 - Go to Window > Package Manager
 - Select Packages: UnityRegisty
 - Search for and install both: "Splines" & "Mathematics"
3. Import build/FancySplines.unitypackage

### Option B: Copy Fancy Splines Folder

1. Open new or existing Unity Project (Universal Render Pipeline)
2. Install Dependencies: Unity Packages "Splines" and "Mathematics"
 - Go to Window > Package Manager
 - Select Packages: UnityRegisty
 - Search for and install both: "Splines" & "Mathematics"
3. Copy code/FancySplines into your Project
 

## Usage

You can find a SampleScene for every functionality of the project:

### MeshExtrusion

This scene showcases the MeshExtrusionTool.

One of the splines already has one attached.

Attach one to the other spline too. Go to the spline -> AddComponent -> "Extrude Mesh Along Spline"

In case you are editing the Positions of the Spline Knots, make sure to update a Parameter of the Extrude Mesh Along Spline script aswell!

In play mode you can fly around to take a closer look.

### ObjectInstantiation

Here you can find an example for Object Instantiation along the spline.

In Order to Instantiate object at a new spline:
-> Add component -> Spline Instantiate -> (in the new component) Add Objects to List called "Items to instantiate".
Further down you can adjust the position, rotation and scale offset of the gameobjects.

Make sure not to use a Prefab as Object to instantiate, unpack it first instead.

In play mode you can fly around with the camera to take a closer look.

### ColorGradients

This scene showcases the color Gradient feature.

CLick on any spline object whose gradient you want to customize.

You can also edit their thickness and detail level in the "Extrude Mesh Along Spline" Component

In play mode you can fly around to take a closer look.

### Textures

Here you can see the Texture mapping in action.

If you want to try other texture you can find more in "Assets/FancySpline/Assets/Textures"

In play more you can fly around with the camera in case you want to take a closer look.

### ConverstionTool

This Scene showcases the Conversion Tool.

In the Scene hierarchy you can Find a GameObject with the ConversionTool attached.

There are two main ways to convert existing data:

1. Edit the script to implement your own logic on how to find the future spline containers as well as their corresponding data.
The ConvertWithScript Prefabs holds some gameobjects with a "Spline" tag, as well as a way to access their spline data. Take a look at ExampleEditedScript.txt to see an example of how one can use this script-template.

2. Add a list of GameObject and their corresponding data. Make sure to get the format correct. An example can bee seen in the ExampleDataList.txt file.
The ConvertWithList Prefab holds some GameObjects with a serialized name.
	
In play mode you can fly around with the camera to take a closer look at the result of the conversion, Press 'esc' to regain control of your mouse. Initially the generated Splines are in Linear Mode, change it to Catmull-Rom Mode and update the ExtrudeMesh Component to get smooth splines instead.




