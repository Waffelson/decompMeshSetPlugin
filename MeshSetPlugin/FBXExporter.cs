using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Frosty.Core;
using Frosty.Core.Screens;
using Frosty.Core.Viewport;
using Frosty.Core.Windows;
using FrostySdk;
using FrostySdk.IO;
using MeshSetPlugin.Fbx;
using MeshSetPlugin.Resources;
using SharpDX;
using SharpDX.Direct3D;
using SharpDX.Direct3D11;

namespace MeshSetPlugin;

public class FBXExporter
{
	private int totalExportCount = 0;

	private int currentProgress = 0;

	private int boneCount;

	private FbxGeometryConverter geomConverter;

	private bool flattenHierarchy = true;

	private bool exportSingleLod = false;

	private FrostyTaskWindow task;

	public FBXExporter(FrostyTaskWindow inTask)
	{
		task = inTask;
	}

	public void ExportFBX(dynamic meshAsset, string filename, string fbxVersion, string units, bool inFlattenHierarchy, bool inExportSingleLod, string skeleton, string fileType, params MeshSet[] meshSets)
	{
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		flattenHierarchy = inFlattenHierarchy;
		exportSingleLod = inExportSingleLod;
		using FbxManager fbxManager = new FbxManager();
		FbxIOSettings fbxIOSettings = new FbxIOSettings(fbxManager, "IOSRoot");
		fbxIOSettings.SetBoolProp("Export|AdvOptGrp|Fbx|Material", pValue: false);
		fbxIOSettings.SetBoolProp("Export|AdvOptGrp|Fbx|Texture", pValue: false);
		fbxIOSettings.SetBoolProp("Export|AdvOptGrp|Fbx|Global_Settings", pValue: true);
		fbxIOSettings.SetBoolProp("Export|AdvOptGrp|Fbx|Shape", pValue: true);
		fbxManager.SetIOSettings(fbxIOSettings);
		FbxScene fbxScene = new FbxScene(fbxManager, "");
		FbxDocumentInfo sceneInfo = new FbxDocumentInfo(fbxManager, "SceneInfo")
		{
			Title = "Frosty FBX Exporter",
			Subject = "Export FBX meshes from Frosty Editor",
			OriginalApplicationVendor = "Frosty Editor",
			OriginalApplicationName = "Frosty Editor",
			OriginalApplicationVersion = Assembly.GetEntryAssembly().GetName().Version.ToString(),
			LastSavedApplicationVendor = "Frosty Editor",
			LastSavedApplicationName = "Frosty Editor",
			LastSavedApplicationVersion = Assembly.GetEntryAssembly().GetName().Version.ToString()
		};
		fbxScene.SceneInfo = sceneInfo;
		geomConverter = new FbxGeometryConverter(fbxManager);
		switch (units)
		{
		case "Millimeters":
			fbxScene.GlobalSettings.SetSystemUnit(FbxSystemUnit.Millimeters);
			break;
		case "Centimeters":
			fbxScene.GlobalSettings.SetSystemUnit(FbxSystemUnit.Centimeters);
			break;
		case "Meters":
			fbxScene.GlobalSettings.SetSystemUnit(FbxSystemUnit.Meters);
			break;
		case "Kilometers":
			fbxScene.GlobalSettings.SetSystemUnit(FbxSystemUnit.Kilometers);
			break;
		}
		totalExportCount++;
		foreach (MeshSet meshSet in meshSets)
		{
			foreach (MeshSetLod lod in meshSet.Lods)
			{
				foreach (MeshSetSection section in lod.Sections)
				{
					totalExportCount += ((section.Name != "") ? 1 : 0);
				}
			}
		}
		List<FbxNode> boneNodes = new List<FbxNode>();
		if (meshSets[0].Lods[0].Type == MeshType.MeshType_Skinned && skeleton != "")
		{
			task.Update("Writing skeleton", (double?)null);
			FbxNode pNode = FBXCreateSkeleton(fbxScene, meshAsset, skeleton, ref boneNodes);
			fbxScene.RootNode.AddChild(pNode);
		}
		else if (meshSets[0].Lods[0].Type == MeshType.MeshType_Composite)
		{
			task.Update("Writing composite skeleton", (double?)null);
			FbxNode pNode2 = FBXCreateCompositeSkeleton(fbxScene, meshSets[0].Lods[0].PartTransforms, ref boneNodes);
			fbxScene.RootNode.AddChild(pNode2);
		}
		currentProgress++;
		int num = 0;
		foreach (MeshSet meshSet2 in meshSets)
		{
			foreach (MeshSetLod lod2 in meshSet2.Lods)
			{
				task.Update("Writing " + lod2.ShortName, (double?)null);
				FBXCreateMesh(fbxScene, lod2, boneNodes, num);
				if (exportSingleLod)
				{
					break;
				}
				num++;
			}
		}
		if (meshSets[0].Type == MeshType.MeshType_Composite)
		{
			MeshSetLod meshSetLod = meshSets[0].Lods[0];
			for (int k = 0; k < meshSetLod.PartTransforms.Count; k++)
			{
				LinearTransform linearTransform = meshSetLod.PartTransforms[k];
				FbxNode fbxNode = boneNodes[k];
				Matrix val = SharpDXUtils.FromLinearTransform((object)linearTransform);
				Vector3 scaleVector = val.ScaleVector;
				Vector3 translationVector = val.TranslationVector;
				Vector3 val2 = SharpDXUtils.ExtractEulerAngles(val);
				fbxNode.LclTranslation = new Vector3(translationVector.X, translationVector.Y, translationVector.Z);
				fbxNode.LclRotation = new Vector3(val2.X, val2.Y, val2.Z);
				fbxNode.LclScaling = new Vector3(scaleVector.X, scaleVector.Y, scaleVector.Z);
			}
		}
		using (FbxExporter fbxExporter = new FbxExporter(fbxManager, ""))
		{
			fbxExporter.SetFileExportVersion("FBX" + fbxVersion + "00");
			int writerFormatCount = fbxManager.IOPluginRegistry.WriterFormatCount;
			for (int l = 0; l < writerFormatCount; l++)
			{
				string writerFormatDescription = fbxManager.IOPluginRegistry.GetWriterFormatDescription(l);
				if (writerFormatDescription.Contains(fileType))
				{
					if (fbxExporter.Initialize(filename, l, fbxIOSettings))
					{
						fbxExporter.Export(fbxScene);
					}
					break;
				}
			}
		}
		geomConverter.Dispose();
	}

	public void ExportFacePoseFBX(string inname, string filename, string skeleton, string fbxVersion, string fileType)
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected Obj, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		using FbxManager fbxManager = new FbxManager();
		FbxIOSettings fbxIOSettings = new FbxIOSettings(fbxManager, "IOSRoot");
		fbxIOSettings.SetBoolProp("Export|AdvOptGrp|Fbx|Material", pValue: false);
		fbxIOSettings.SetBoolProp("Export|AdvOptGrp|Fbx|Texture", pValue: false);
		fbxIOSettings.SetBoolProp("Export|AdvOptGrp|Fbx|Global_Settings", pValue: true);
		fbxIOSettings.SetBoolProp("Export|AdvOptGrp|Fbx|Shape", pValue: true);
		fbxManager.SetIOSettings(fbxIOSettings);
		FbxScene fbxScene = new FbxScene(fbxManager, "");
		FbxDocumentInfo sceneInfo = new FbxDocumentInfo(fbxManager, "SceneInfo")
		{
			Title = "Frosty FBX Exporter",
			Subject = "Export FBX meshes from Frosty Editor",
			OriginalApplicationVendor = "Frosty Editor",
			OriginalApplicationName = "Frosty Editor",
			OriginalApplicationVersion = Assembly.GetEntryAssembly().GetName().Version.ToString(),
			LastSavedApplicationVendor = "Frosty Editor",
			LastSavedApplicationName = "Frosty Editor",
			LastSavedApplicationVersion = Assembly.GetEntryAssembly().GetName().Version.ToString()
		};
		fbxScene.SceneInfo = sceneInfo;
		fbxScene.GlobalSettings.SetSystemUnit(FbxSystemUnit.Centimeters);
		List<FbxNode> boneNodes = new List<FbxNode>();
		FbxNode pNode = FBXCreateSkeleton(fbxScene, null, skeleton, ref boneNodes);
		fbxScene.RootNode.AddChild(pNode);
		foreach (FbxNode item in boneNodes)
		{
			if (item.Name.Contains("FacialRoot"))
			{
				continue;
			}
			NativeReader val = new NativeReader((Stream)new FileStream(inname, FileMode.Open, FileAccess.Read));
			try
			{
				while (val.Position < val.Length)
				{
					string text = val.ReadNullTerminatedString();
					uint num = val.ReadUInt((Endian)0);
					Quaternion val2 = default;
					Vector3 lclTranslation = default;
					Vector3 lclScaling = default;
					switch (num)
					{
					case 14u:
						val2.X = val.ReadFloat((Endian)0);
						val2.Y = val.ReadFloat((Endian)0);
						val2.Z = val.ReadFloat((Endian)0);
						val2.W = val.ReadFloat((Endian)0);
						break;
					case 2049856663u:
						lclTranslation.X = val.ReadFloat((Endian)0);
						lclTranslation.Y = val.ReadFloat((Endian)0);
						lclTranslation.Z = val.ReadFloat((Endian)0);
						break;
					default:
						lclScaling.X = val.ReadFloat((Endian)0);
						lclScaling.Y = val.ReadFloat((Endian)0);
						lclScaling.Z = val.ReadFloat((Endian)0);
						break;
					}
					if (text.ToLower() == item.Name.ToLower())
					{
						switch (num)
						{
						case 2049856663u:
							item.LclTranslation = lclTranslation;
							break;
						case 14u:
						{
							Vector3 lclRotation = SharpDXUtils.ExtractEulerAngles(Matrix.RotationQuaternion(val2));
							item.LclRotation = lclRotation;
							break;
						}
						default:
							item.LclScaling = lclScaling;
							break;
						}
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		using FbxExporter fbxExporter = new FbxExporter(fbxManager, "");
		fbxExporter.SetFileExportVersion("FBX" + fbxVersion + "00");
		int writerFormatCount = fbxManager.IOPluginRegistry.WriterFormatCount;
		for (int i = 0; i < writerFormatCount; i++)
		{
			string writerFormatDescription = fbxManager.IOPluginRegistry.GetWriterFormatDescription(i);
			if (writerFormatDescription.Contains(fileType))
			{
				if (fbxExporter.Initialize(filename, i, fbxIOSettings))
				{
					fbxExporter.Export(fbxScene);
				}
				break;
			}
		}
	}

	private FbxNode FBXCreateCompositeSkeleton(FbxScene scene, List<LinearTransform> partTransforms, ref List<FbxNode> boneNodes)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		FbxSkeleton fbxSkeleton = new FbxSkeleton(scene, "ROOT");
		fbxSkeleton.SetSkeletonType(FbxSkeleton.EType.eRoot);
		fbxSkeleton.Size = 1.0;
		FbxNode fbxNode = new FbxNode(scene, "ROOT");
		fbxNode.SetNodeAttribute(fbxSkeleton);
		Matrix identity = Matrix.Identity;
		Vector3 scaleVector = identity.ScaleVector;
		Vector3 translationVector = identity.TranslationVector;
		Vector3 val = SharpDXUtils.ExtractEulerAngles(identity);
		fbxNode.LclTranslation = new Vector3(translationVector.X, translationVector.Y, translationVector.Z);
		fbxNode.LclRotation = new Vector3(val.X, val.Y, val.Z);
		foreach (LinearTransform partTransform in partTransforms)
		{
			string pName = "PART_" + num;
			fbxSkeleton = new FbxSkeleton(scene, pName);
			fbxSkeleton.SetSkeletonType(FbxSkeleton.EType.eLimbNode);
			fbxSkeleton.Size = 1.0;
			FbxNode fbxNode2 = new FbxNode(scene, pName);
			fbxNode2.SetNodeAttribute(fbxSkeleton);
			identity = Matrix.Identity;
			scaleVector = identity.ScaleVector;
			translationVector = identity.TranslationVector;
			val = SharpDXUtils.ExtractEulerAngles(identity);
			fbxNode2.LclTranslation = new Vector3(translationVector.X, translationVector.Y, translationVector.Z);
			fbxNode2.LclRotation = new Vector3(val.X, val.Y, val.Z);
			boneNodes.Add(fbxNode2);
			fbxNode.AddChild(fbxNode2);
			num++;
		}
		return fbxNode;
	}

	private FbxNode FBXCreateSkeleton(FbxScene scene, dynamic meshAsset, string skeleton, ref List<FbxNode> boneNodes)
	{
		//IL_0d64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0feb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff9: Unknown result type (might be due to invalid IL or missing references)
		//IL_209a: Unknown result type (might be due to invalid IL or missing references)
		//IL_209f: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_20fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2104: Unknown result type (might be due to invalid IL or missing references)
		//IL_210b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2118: Unknown result type (might be due to invalid IL or missing references)
		//IL_211f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2126: Unknown result type (might be due to invalid IL or missing references)
		//IL_212d: Unknown result type (might be due to invalid IL or missing references)
		dynamic rootObject = App.AssetManager.GetEbx(App.AssetManager.GetEbxEntry(skeleton), false).RootObject;
		boneCount = rootObject.BoneNames.Count;
		for (int i = 0; i < boneCount; i++)
		{
			dynamic val = rootObject.LocalPose;
			Matrix val2 = new Matrix(val[i].right.x, val[i].right.y, val[i].right.z, 0f, val[i].up.x, val[i].up.y, val[i].up.z, 0f, val[i].forward.x, val[i].forward.y, val[i].forward.z, 0f, val[i].trans.x, val[i].trans.y, val[i].trans.z, 1f);
			Vector3 scaleVector = val2.ScaleVector;
			Vector3 translationVector = val2.TranslationVector;
			Vector3 val3 = SharpDXUtils.ExtractEulerAngles(val2);
			FbxSkeleton fbxSkeleton = new FbxSkeleton(scene, rootObject.BoneNames[i]);
			fbxSkeleton.SetSkeletonType((i != 0) ? FbxSkeleton.EType.eLimbNode : FbxSkeleton.EType.eRoot);
			fbxSkeleton.Size = 1.0;
			FbxNode fbxNode = new FbxNode(scene, rootObject.BoneNames[i]);
			fbxNode.SetNodeAttribute(fbxSkeleton);
			fbxNode.LclTranslation = new Vector3(translationVector.X, translationVector.Y, translationVector.Z);
			fbxNode.LclRotation = new Vector3(val3.X, val3.Y, val3.Z);
			if (i != 0)
			{
				int index = rootObject.Hierarchy[i];
				boneNodes[index].AddChild(fbxNode);
			}
			boneNodes.Add(fbxNode);
		}
		bool flag = ProfilesLibrary.DataVersion == 20171117 || ProfilesLibrary.DataVersion == 20180628 || ProfilesLibrary.DataVersion == 20190905;
		if (flag || ((flag | (ProfilesLibrary.DataVersion == 20201001 && meshAsset != null)) ? true : false))
		{
			int num = 0;
			dynamic val4 = meshAsset.SkinnedProceduralAnimation;
			foreach (dynamic item in val4.Bones)
			{
				string pName = "PROC_Bone" + num++;
				FbxNode fbxNode2 = boneNodes[item.ParentIndex];
				Matrix val5 = new Matrix(item.Pose.right.x, item.Pose.right.y, item.Pose.right.z, 0f, item.Pose.up.x, item.Pose.up.y, item.Pose.up.z, 0f, item.Pose.forward.x, item.Pose.forward.y, item.Pose.forward.z, 0f, item.Pose.trans.x, item.Pose.trans.y, item.Pose.trans.z, 1f);
				Vector3 scaleVector2 = val5.ScaleVector;
				Vector3 translationVector2 = val5.TranslationVector;
				Vector3 val6 = SharpDXUtils.ExtractEulerAngles(val5);
				FbxSkeleton fbxSkeleton2 = new FbxSkeleton(scene, pName);
				fbxSkeleton2.SetSkeletonType(FbxSkeleton.EType.eLimbNode);
				fbxSkeleton2.Size = 1.0;
				FbxNode fbxNode3 = new FbxNode(scene, pName);
				fbxNode3.SetNodeAttribute(fbxSkeleton2);
				fbxNode3.LclTranslation = new Vector3(translationVector2.X, translationVector2.Y, translationVector2.Z);
				fbxNode3.LclRotation = new Vector3(val6.X, val6.Y, val6.Z);
				fbxNode2.AddChild(fbxNode3);
				boneNodes.Add(fbxNode3);
			}
		}
		return boneNodes[0];
	}

	private void FBXCreateMesh(FbxScene scene, MeshSetLod lod, List<FbxNode> boneNodes, int lodIdx)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		int indexSize = lod.IndexUnitSize / 8;
		FbxNode fbxNode = (flattenHierarchy ? scene.RootNode : new FbxNode(scene, lod.ShortName));
		foreach (MeshSetSection section in lod.Sections)
		{
			if (section.Name == "")
			{
				continue;
			}
			task.Update((string)null, (double?)((double)currentProgress++ / (double)totalExportCount * 100.0));
			Stream stream = ((lod.ChunkId != Guid.Empty) ? App.AssetManager.GetChunk(App.AssetManager.GetChunkEntry(lod.ChunkId)) : new MemoryStream(lod.InlineData));
			NativeReader val = new NativeReader(stream);
			try
			{
				FbxNode fbxNode2 = FBXExportSubObject(scene, section, lod.VertexBufferSize, indexSize, val);
				if (flattenHierarchy)
				{
					fbxNode2.Name = $"{section.Name}:lod{lodIdx}";
				}
				fbxNode.AddChild(fbxNode2);
				if ((lod.Type != MeshType.MeshType_Skinned && lod.Type != MeshType.MeshType_Composite) || boneNodes.Count <= 0)
				{
					continue;
				}
				List<ushort> list = section.BoneList;
				if (lod.Type == MeshType.MeshType_Composite && lod.PartTransforms.Count != 0)
				{
					list = new List<ushort>();
					for (ushort num = 0; num < lod.PartTransforms.Count; num++)
					{
						list.Add(num);
					}
				}
				if (ProfilesLibrary.DataVersion == 20160927 || ProfilesLibrary.DataVersion == 20170929 || ProfilesLibrary.DataVersion == 20180807 || ProfilesLibrary.DataVersion == 20180914 || ProfilesLibrary.DataVersion == 20180628 || ProfilesLibrary.DataVersion == 20190911)
				{
					list.Clear();
					for (ushort num2 = 0; num2 < boneNodes.Count; num2++)
					{
						list.Add(num2);
					}
				}
				FBXCreateSkin(scene, section, fbxNode2, boneNodes, list, lod.Type, val);
				FBXCreateBindPose(scene, section, fbxNode2);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if (!flattenHierarchy)
		{
			scene.RootNode.AddChild(fbxNode);
		}
	}

	private void FBXCreateSkin(FbxScene scene, MeshSetSection section, FbxNode actor, List<FbxNode> boneNodes, List<ushort> boneList, MeshType meshType, NativeReader reader)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Invalid comparison between Unknown and I4
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Invalid comparison between Unknown and I4
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Invalid comparison between Unknown and I4
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Invalid comparison between Unknown and I4
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Invalid comparison between Unknown and I4
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Invalid comparison between Unknown and I4
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Invalid comparison between Unknown and I4
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Invalid comparison between Unknown and I4
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Invalid comparison between Unknown and I4
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Invalid comparison between Unknown and I4
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Invalid comparison between Unknown and I4
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Invalid comparison between Unknown and I4
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Invalid comparison between Unknown and I4
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Invalid comparison between Unknown and I4
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Invalid comparison between Unknown and I4
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Invalid comparison between Unknown and I4
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Invalid comparison between Unknown and I4
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Invalid comparison between Unknown and I4
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Invalid comparison between Unknown and I4
		FbxMesh fbxMesh = new FbxMesh(actor.GetNodeAttribute(FbxNodeAttribute.EType.eMesh));
		FbxSkin fbxSkin = new FbxSkin(scene, "");
		List<FbxCluster> list = new List<FbxCluster>();
		for (int i = 0; i < section.VertexCount; i++)
		{
			ushort[] array = new ushort[8];
			float[] array2 = new float[8];
			int num = 0;
			Stream[] streams = section.GeometryDeclDesc[0].Streams;
			foreach (Stream val in streams)
			{
				if (val.VertexStride == 0)
				{
					continue;
				}
				int num2 = 0;
				Element[] elements = section.GeometryDeclDesc[0].Elements;
				for (int k = 0; k < elements.Length; k++)
				{
					Element val2 = elements[k];
					if (num2 >= num && num2 < num + val.VertexStride && ((int)val2.Usage == 2 || (int)val2.Usage == 3 || (int)val2.Usage == 4 || (int)val2.Usage == 5))
					{
						reader.Position = section.VertexOffset + num * section.VertexCount + i * val.VertexStride + (num2 - num);
						if ((int)val2.Usage == 2)
						{
							if ((int)val2.Format == 10 || (int)val2.Format == 11 || (int)val2.Format == 12 || (int)val2.Format == 13)
							{
								array[3] = reader.ReadByte();
								array[2] = reader.ReadByte();
								array[1] = reader.ReadByte();
								array[0] = reader.ReadByte();
							}
							else if ((int)val2.Format == 23 || (int)val2.Format == 25)
							{
								array[3] = reader.ReadUShort((Endian)0);
								array[2] = reader.ReadUShort((Endian)0);
								array[1] = reader.ReadUShort((Endian)0);
								array[0] = reader.ReadUShort((Endian)0);
							}
						}
						else if ((int)val2.Usage == 3)
						{
							if ((int)val2.Format == 10 || (int)val2.Format == 11 || (int)val2.Format == 12 || (int)val2.Format == 13)
							{
								array[7] = reader.ReadByte();
								array[6] = reader.ReadByte();
								array[5] = reader.ReadByte();
								array[4] = reader.ReadByte();
							}
							else if ((int)val2.Format == 23 || (int)val2.Format == 25)
							{
								array[7] = reader.ReadUShort((Endian)0);
								array[6] = reader.ReadUShort((Endian)0);
								array[5] = reader.ReadUShort((Endian)0);
								array[4] = reader.ReadUShort((Endian)0);
							}
						}
						else if ((int)val2.Usage == 4)
						{
							array2[3] = (float)(int)reader.ReadByte() / 255f;
							array2[2] = (float)(int)reader.ReadByte() / 255f;
							array2[1] = (float)(int)reader.ReadByte() / 255f;
							array2[0] = (float)(int)reader.ReadByte() / 255f;
						}
						else if ((int)val2.Usage == 5)
						{
							array2[7] = (float)(int)reader.ReadByte() / 255f;
							array2[6] = (float)(int)reader.ReadByte() / 255f;
							array2[5] = (float)(int)reader.ReadByte() / 255f;
							array2[4] = (float)(int)reader.ReadByte() / 255f;
						}
					}
					num2 += val2.Size;
				}
				num += val.VertexStride;
			}
			if (meshType == MeshType.MeshType_Composite)
			{
				array2[0] = 1f;
			}
			for (int l = 0; l < 8; l++)
			{
				if (array2[l] > 0f)
				{
					int num3 = array[l];
					if (ProfilesLibrary.DataVersion != 20180628 && ProfilesLibrary.DataVersion != 20171117 && ProfilesLibrary.DataVersion != 20190905 && ProfilesLibrary.DataVersion != 20201001)
					{
						num3 = boneList[num3];
					}
					if ((num3 & 0x8000) != 0)
					{
						num3 = num3 - 32768 + boneCount;
					}
					while (num3 >= list.Count)
					{
						list.Add(null);
					}
					if (list[num3] == null)
					{
						list[num3] = new FbxCluster(scene, "");
						list[num3].SetLink(boneNodes[num3]);
						list[num3].SetLinkMode(FbxCluster.ELinkMode.eTotalOne);
						FbxAMatrix transformLinkMatrix = boneNodes[num3].EvaluateGlobalTransform();
						list[num3].SetTransformLinkMatrix(transformLinkMatrix);
						fbxSkin.AddCluster(list[num3]);
					}
					list[num3].AddControlPointIndex(i, array2[l]);
				}
			}
		}
		fbxMesh.AddDeformer(fbxSkin);
	}

	private void FBXCreateBindPose(FbxScene scene, MeshSetSection section, FbxNode actor)
	{
		List<FbxNode> list = new List<FbxNode>();
		FbxMesh fbxMesh = new FbxMesh(actor.GetNodeAttribute(FbxNodeAttribute.EType.eMesh));
		int deformerCount = fbxMesh.GetDeformerCount(FbxDeformer.EDeformerType.eSkin);
		int num = 0;
		for (int i = 0; i < deformerCount; i++)
		{
			FbxSkin fbxSkin = new FbxSkin(fbxMesh.GetDeformer(i, FbxDeformer.EDeformerType.eSkin));
			num += fbxSkin.ClusterCount;
		}
		if (num > 0)
		{
			for (int j = 0; j < deformerCount; j++)
			{
				FbxSkin fbxSkin2 = new FbxSkin(fbxMesh.GetDeformer(j, FbxDeformer.EDeformerType.eSkin));
				for (int k = 0; k < fbxSkin2.ClusterCount; k++)
				{
					FbxNode link = fbxSkin2.GetCluster(k).GetLink();
					FBXAddNodeRecursively(list, link);
				}
			}
			list.Add(actor);
		}
		if (list.Count > 0)
		{
			FbxPose fbxPose = new FbxPose(scene, section.Name)
			{
				IsBindPose = true
			};
			for (int l = 0; l < list.Count; l++)
			{
				FbxNode fbxNode = list[l];
				FbxMatrix matrix = new FbxMatrix(fbxNode.EvaluateGlobalTransform());
				fbxPose.Add(fbxNode, matrix);
			}
			scene.AddPose(fbxPose);
		}
	}

	private unsafe FbxNode FBXExportSubObject(FbxScene scene, MeshSetSection section, long indicesOffset, int indexSize, NativeReader reader)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fae: Expected Obj, but got Unknown
		//IL_0fb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1003: Expected Obj, but got Unknown
		//IL_1007: Unknown result type (might be due to invalid IL or missing references)
		//IL_1010: Unknown result type (might be due to invalid IL or missing references)
		//IL_101c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1025: Unknown result type (might be due to invalid IL or missing references)
		//IL_102d: Unknown result type (might be due to invalid IL or missing references)
		//IL_104f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1051: Unknown result type (might be due to invalid IL or missing references)
		//IL_1058: Expected Obj, but got Unknown
		//IL_105e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1068: Unknown result type (might be due to invalid IL or missing references)
		//IL_1071: Unknown result type (might be due to invalid IL or missing references)
		//IL_108a: Unknown result type (might be due to invalid IL or missing references)
		//IL_108c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1091: Unknown result type (might be due to invalid IL or missing references)
		//IL_1093: Unknown result type (might be due to invalid IL or missing references)
		//IL_109a: Expected Obj, but got Unknown
		//IL_109e: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a5: Expected Obj, but got Unknown
		//IL_10b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Invalid comparison between Unknown and I4
		//IL_0da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1201: Unknown result type (might be due to invalid IL or missing references)
		//IL_1209: Unknown result type (might be due to invalid IL or missing references)
		//IL_1211: Unknown result type (might be due to invalid IL or missing references)
		//IL_122f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1237: Unknown result type (might be due to invalid IL or missing references)
		//IL_123f: Unknown result type (might be due to invalid IL or missing references)
		//IL_125c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1264: Unknown result type (might be due to invalid IL or missing references)
		//IL_126c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Invalid comparison between Unknown and I4
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Invalid comparison between Unknown and I4
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Invalid comparison between Unknown and I4
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Invalid comparison between Unknown and I4
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Invalid comparison between Unknown and I4
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Invalid comparison between Unknown and I4
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Invalid comparison between Unknown and I4
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Invalid comparison between Unknown and I4
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Invalid comparison between Unknown and I4
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Invalid comparison between Unknown and I4
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Invalid comparison between Unknown and I4
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Invalid comparison between Unknown and I4
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Invalid comparison between Unknown and I4
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Invalid comparison between Unknown and I4
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Invalid comparison between Unknown and I4
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Invalid comparison between Unknown and I4
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Invalid comparison between Unknown and I4
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Invalid comparison between Unknown and I4
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_0831: Unknown result type (might be due to invalid IL or missing references)
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Invalid comparison between Unknown and I4
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_070b: Invalid comparison between Unknown and I4
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Invalid comparison between Unknown and I4
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Invalid comparison between Unknown and I4
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Invalid comparison between Unknown and I4
		//IL_0859: Unknown result type (might be due to invalid IL or missing references)
		//IL_085b: Unknown result type (might be due to invalid IL or missing references)
		//IL_080d: Unknown result type (might be due to invalid IL or missing references)
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0952: Unknown result type (might be due to invalid IL or missing references)
		//IL_0954: Unknown result type (might be due to invalid IL or missing references)
		//IL_095b: Invalid comparison between Unknown and I4
		//IL_08bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_0989: Unknown result type (might be due to invalid IL or missing references)
		//IL_099a: Unknown result type (might be due to invalid IL or missing references)
		//IL_099c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Invalid comparison between Unknown and I4
		//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Invalid comparison between Unknown and I4
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b7: Invalid comparison between Unknown and I4
		//IL_0adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Invalid comparison between Unknown and I4
		//IL_09c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af1: Invalid comparison between Unknown and I4
		//IL_0a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a29: Invalid comparison between Unknown and I4
		//IL_09fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5b: Invalid comparison between Unknown and I4
		//IL_0c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c19: Invalid comparison between Unknown and I4
		//IL_0b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc5: Invalid comparison between Unknown and I4
		//IL_0c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b71: Invalid comparison between Unknown and I4
		//IL_0b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be9: Unknown result type (might be due to invalid IL or missing references)
		FbxNode fbxNode = new FbxNode(scene, section.Name);
		FbxMesh fbxMesh = new FbxMesh(scene, section.Name);
		FbxLayerElementNormal fbxLayerElementNormal = null;
		FbxLayerElementTangent fbxLayerElementTangent = null;
		FbxLayerElementBinormal fbxLayerElementBinormal = null;
		FbxLayerElementVertexColor[] array = new FbxLayerElementVertexColor[15];
		FbxLayerElementUV[] array2 = new FbxLayerElementUV[15];
		Dictionary<VertexElementUsage, int> dictionary = new Dictionary<VertexElementUsage, int>();
		Dictionary<VertexElementUsage, int> dictionary2 = new Dictionary<VertexElementUsage, int>();
		reader.Position = section.VertexOffset;
		fbxMesh.InitControlPoints((int)section.VertexCount);
		IntPtr controlPoints = fbxMesh.GetControlPoints();
		int num = 0;
		int num2 = 0;
		bool flag = false;
		bool flag2 = false;
		Vector3 val = default;
		Vector3 val2 = default;
		Vector3 val3 = default;
		List<float> list = new List<float>();
		List<object> list2 = new List<object>();
		for (int i = 0; i < section.GeometryDeclDesc[0].Streams.Length; i++)
		{
			Stream val4 = section.GeometryDeclDesc[0].Streams[i];
			if (val4.VertexStride == 0)
			{
				continue;
			}
			for (int j = 0; j < section.VertexCount; j++)
			{
				int num3 = 0;
				Element[] elements = section.GeometryDeclDesc[0].Elements;
				for (int k = 0; k < elements.Length; k++)
				{
					Element val5 = elements[k];
					if ((int)val5.Usage == 0 || val5.StreamIndex != i || num3 >= val4.VertexStride)
					{
						continue;
					}
					if ((int)val5.Usage == 1)
					{
						double* ptr = (double*)(void*)controlPoints;
						if ((int)val5.Format == 3)
						{
							ptr[j * 4] = reader.ReadFloat((Endian)0);
							ptr[j * 4 + 1] = reader.ReadFloat((Endian)0);
							ptr[j * 4 + 2] = reader.ReadFloat((Endian)0);
						}
						else if ((int)val5.Format == 7 || (int)val5.Format == 8)
						{
							ptr[j * 4] = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
							ptr[j * 4 + 1] = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
							ptr[j * 4 + 2] = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
							if ((int)val5.Format == 8)
							{
								reader.ReadUShort((Endian)0);
							}
						}
					}
					else if ((int)val5.Usage == 9)
					{
						if ((int)val5.Format == 8 || (int)val5.Format == 4)
						{
							if (fbxLayerElementTangent == null)
							{
								fbxLayerElementTangent = new FbxLayerElementTangent(fbxMesh, "")
								{
									MappingMode = EMappingMode.eByControlPoint,
									ReferenceMode = EReferenceMode.eDirect
								};
							}
							if ((int)val5.Format == 8)
							{
								val2.X = 0f - HalfUtils.Unpack(reader.ReadUShort((Endian)0));
								val2.Y = 0f - HalfUtils.Unpack(reader.ReadUShort((Endian)0));
								val2.Z = 0f - HalfUtils.Unpack(reader.ReadUShort((Endian)0));
								list.Add(HalfUtils.Unpack(reader.ReadUShort((Endian)0)));
							}
							else
							{
								val2.X = 0f - reader.ReadFloat((Endian)0);
								val2.Y = 0f - reader.ReadFloat((Endian)0);
								val2.Z = 0f - reader.ReadFloat((Endian)0);
								list.Add(reader.ReadFloat((Endian)0));
							}
						}
						else if ((int)val5.Format == 1)
						{
							list.Add(reader.ReadFloat((Endian)0));
						}
						else
						{
							list.Add(HalfUtils.Unpack(reader.ReadUShort((Endian)0)));
						}
						flag = true;
					}
					else if ((int)val5.Usage == 6)
					{
						if (fbxLayerElementNormal == null)
						{
							fbxLayerElementNormal = new FbxLayerElementNormal(fbxMesh, "")
							{
								MappingMode = EMappingMode.eByControlPoint,
								ReferenceMode = EReferenceMode.eDirect
							};
						}
						val.X = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
						val.Y = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
						val.Z = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
						fbxLayerElementNormal.DirectArray.Add(val.X, val.Y, val.Z);
						val3.Y = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
					}
					else if ((int)val5.Usage == 8)
					{
						if (fbxLayerElementBinormal == null)
						{
							fbxLayerElementBinormal = new FbxLayerElementBinormal(fbxMesh, "")
							{
								MappingMode = EMappingMode.eByControlPoint,
								ReferenceMode = EReferenceMode.eDirect
							};
						}
						val3.X = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
						val3.Y = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
						val3.Z = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
						fbxLayerElementBinormal.DirectArray.Add(val3.X, val3.Y, val3.Z);
						reader.ReadUShort((Endian)0);
					}
					else if ((int)val5.Usage == 7)
					{
						if (fbxLayerElementTangent == null)
						{
							fbxLayerElementTangent = new FbxLayerElementTangent(fbxMesh, "")
							{
								MappingMode = EMappingMode.eByControlPoint,
								ReferenceMode = EReferenceMode.eDirect
							};
						}
						val2.X = 0f - HalfUtils.Unpack(reader.ReadUShort((Endian)0));
						val2.Y = 0f - HalfUtils.Unpack(reader.ReadUShort((Endian)0));
						val2.Z = 0f - HalfUtils.Unpack(reader.ReadUShort((Endian)0));
						fbxLayerElementTangent.DirectArray.Add(val2.X, val2.Y, val2.Z);
						val3.Z = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
					}
					else if ((int)val5.Usage == 52)
					{
						if (fbxLayerElementTangent == null)
						{
							fbxLayerElementNormal = new FbxLayerElementNormal(fbxMesh, "")
							{
								MappingMode = EMappingMode.eByControlPoint,
								ReferenceMode = EReferenceMode.eDirect
							};
							fbxLayerElementTangent = new FbxLayerElementTangent(fbxMesh, "")
							{
								MappingMode = EMappingMode.eByControlPoint,
								ReferenceMode = EReferenceMode.eDirect
							};
							fbxLayerElementBinormal = new FbxLayerElementBinormal(fbxMesh, "")
							{
								MappingMode = EMappingMode.eByControlPoint,
								ReferenceMode = EReferenceMode.eDirect
							};
						}
						if ((int)val5.Format == 13)
						{
							list2.Add((object)new Vector4((float)(int)reader.ReadByte() / 255f, (float)(int)reader.ReadByte() / 255f, (float)(int)reader.ReadByte() / 255f, (float)(int)reader.ReadByte() / 255f));
						}
						else if ((int)val5.Format == 25)
						{
							list2.Add((object)new Vector4((float)(int)reader.ReadUShort((Endian)0) / 65535f, (float)(int)reader.ReadUShort((Endian)0) / 65535f, (float)(int)reader.ReadUShort((Endian)0) / 65535f, (float)(int)reader.ReadUShort((Endian)0) / 65535f));
						}
						else if ((int)val5.Format == 32)
						{
							list2.Add(reader.ReadUInt((Endian)0));
						}
						flag2 = true;
					}
					else if ((int)val5.Usage >= 33 && (int)val5.Usage <= 40)
					{
						if (!dictionary.ContainsKey(val5.Usage))
						{
							array2[num] = new FbxLayerElementUV(fbxMesh, "UVChannel" + num)
							{
								MappingMode = EMappingMode.eByControlPoint,
								ReferenceMode = EReferenceMode.eDirect
							};
							dictionary.Add(val5.Usage, num);
							num++;
						}
						float num4;
						float num5;
						if ((int)val5.Format == 2)
						{
							num4 = reader.ReadFloat((Endian)0);
							num5 = 1f - reader.ReadFloat((Endian)0);
						}
						else
						{
							num4 = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
							num5 = 1f - HalfUtils.Unpack(reader.ReadUShort((Endian)0));
						}
						array2[dictionary[val5.Usage]].DirectArray.Add(num4, num5);
					}
					else if ((int)val5.Usage >= 30 && (int)val5.Usage <= 31)
					{
						if (!dictionary2.ContainsKey(val5.Usage))
						{
							array[num2] = new FbxLayerElementVertexColor(fbxMesh, "VColor" + (num2 + 1))
							{
								MappingMode = EMappingMode.eByControlPoint,
								ReferenceMode = EReferenceMode.eDirect
							};
							dictionary2.Add(val5.Usage, num2);
							num2++;
						}
						array[dictionary2[val5.Usage]].DirectArray.Add((double)(int)reader.ReadByte() / 255.0, (double)(int)reader.ReadByte() / 255.0, (double)(int)reader.ReadByte() / 255.0, (double)(int)reader.ReadByte() / 255.0);
					}
					else if ((int)val5.Usage == 42)
					{
						reader.Position += val5.Size;
					}
					else if ((int)val5.Usage == 41)
					{
						reader.Position += val5.Size;
					}
					else
					{
						VertexElementUsage usage = val5.Usage;
						string pName = ((object)usage/*cast due to constrained. prefix*/).ToString();
						if ((int)val5.Format == 6 || (int)val5.Format == 2 || (int)val5.Format == 19)
						{
							if (!dictionary.ContainsKey(val5.Usage))
							{
								array2[num] = new FbxLayerElementUV(fbxMesh, pName)
								{
									MappingMode = EMappingMode.eByControlPoint,
									ReferenceMode = EReferenceMode.eDirect
								};
								dictionary.Add(val5.Usage, num);
								num++;
							}
							float num6 = 0f;
							float num7 = 0f;
							if ((int)val5.Format == 6)
							{
								num6 = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
								num7 = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
							}
							else if ((int)val5.Format == 2)
							{
								num6 = reader.ReadFloat((Endian)0);
								num7 = reader.ReadFloat((Endian)0);
							}
							else
							{
								num6 = (float)reader.ReadShort((Endian)0) / 32767f * 0.5f + 0.5f;
								num7 = (float)reader.ReadShort((Endian)0) / 32767f * 0.5f + 0.5f;
							}
							array2[dictionary[val5.Usage]].DirectArray.Add(num6, num7);
						}
						else if ((int)val5.Format == 8 || (int)val5.Format == 4)
						{
							if (!dictionary2.ContainsKey(val5.Usage))
							{
								array[num2] = new FbxLayerElementVertexColor(fbxMesh, pName)
								{
									MappingMode = EMappingMode.eByControlPoint,
									ReferenceMode = EReferenceMode.eDirect
								};
								dictionary2.Add(val5.Usage, num2);
								num2++;
							}
							float num8 = 0f;
							float num9 = 0f;
							float num10 = 0f;
							float num11 = 0f;
							if ((int)val5.Format == 8)
							{
								num8 = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
								num9 = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
								num10 = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
								num11 = HalfUtils.Unpack(reader.ReadUShort((Endian)0));
							}
							else
							{
								num8 = reader.ReadFloat((Endian)0);
								num9 = reader.ReadFloat((Endian)0);
								num10 = reader.ReadFloat((Endian)0);
								num11 = reader.ReadFloat((Endian)0);
							}
							array[dictionary2[val5.Usage]].DirectArray.Add(num8, num9, num10, num11);
						}
						else if ((int)val5.Format == 1)
						{
							if (!dictionary2.ContainsKey(val5.Usage))
							{
								array[num2] = new FbxLayerElementVertexColor(fbxMesh, pName)
								{
									MappingMode = EMappingMode.eByControlPoint,
									ReferenceMode = EReferenceMode.eDirect
								};
								dictionary2.Add(val5.Usage, num2);
								num2++;
							}
							float num12 = reader.ReadFloat((Endian)0);
							array[dictionary2[val5.Usage]].DirectArray.Add(num12, 0.0, 0.0);
						}
						else if ((int)val5.Format == 26)
						{
							if (!dictionary2.ContainsKey(val5.Usage))
							{
								array[num2] = new FbxLayerElementVertexColor(fbxMesh, pName)
								{
									MappingMode = EMappingMode.eByControlPoint,
									ReferenceMode = EReferenceMode.eDirect
								};
								dictionary2.Add(val5.Usage, num2);
								num2++;
							}
							int num13 = reader.ReadInt((Endian)0);
							array[dictionary2[val5.Usage]].DirectArray.Add((float)num13 / 255f, 0.0, 0.0);
						}
						else
						{
							reader.Position += val5.Size;
						}
					}
					num3 += val5.Size;
				}
				if (num3 != val4.VertexStride)
				{
					reader.Position += val4.VertexStride - num3;
				}
			}
		}
		if (flag)
		{
			fbxLayerElementBinormal = new FbxLayerElementBinormal(fbxMesh, "")
			{
				MappingMode = EMappingMode.eByControlPoint,
				ReferenceMode = EReferenceMode.eDirect
			};
			for (int l = 0; l < section.VertexCount; l++)
			{
				fbxLayerElementNormal.DirectArray.GetAt(l, out Vector4 outValue);
				fbxLayerElementTangent.DirectArray.GetAt(l, out Vector4 outValue2);
				val = new Vector3(outValue.X, outValue.Y, outValue.Z);
				val2 = new Vector3(outValue2.X, outValue2.Y, outValue2.Z);
				val3 = Vector3.Cross(val, val2) * list[l];
				fbxLayerElementBinormal.DirectArray.Add(val3.X, val3.Y, val3.Z);
			}
		}
		if (flag2)
		{
			string text = "UnpackAxisAngle";
			int num14 = list2.Count * 4 * 4;
			if (list2[0] is uint)
			{
				text = "UnpackQuaternion";
				num14 = list2.Count * 4;
			}
			Device device = FrostyDeviceManager.Current.GetDevice();
			ComputeShader shader = FrostyShaderDb.GetShader<ComputeShader>(device, text);
			Buffer val6 = new Buffer(device, new BufferDescription
			{
				BindFlags = (BindFlags)8,
				CpuAccessFlags = (CpuAccessFlags)65536,
				OptionFlags = (ResourceOptionFlags)64,
				SizeInBytes = num14,
				StructureByteStride = 4,
				Usage = (ResourceUsage)0
			});
			Buffer val7 = new Buffer(device, new BufferDescription
			{
				BindFlags = (BindFlags)128,
				CpuAccessFlags = (CpuAccessFlags)0,
				OptionFlags = (ResourceOptionFlags)64,
				SizeInBytes = list2.Count * 3 * 4 * 4,
				StructureByteStride = 16,
				Usage = (ResourceUsage)0
			});
			Buffer val8 = new Buffer(device, new BufferDescription
			{
				BindFlags = (BindFlags)0,
				CpuAccessFlags = (CpuAccessFlags)131072,
				OptionFlags = (ResourceOptionFlags)64,
				Usage = (ResourceUsage)3,
				SizeInBytes = list2.Count * 3 * 4 * 4,
				StructureByteStride = 16
			});
			ShaderResourceView val9 = new ShaderResourceView(device, (Resource)(object)val6, new ShaderResourceViewDescription
			{
				Dimension = (ShaderResourceViewDimension)11,
				BufferEx = new ExtendedBufferResource
				{
					ElementCount = num14 / 4,
					FirstElement = 0
				}
			});
			UnorderedAccessView val10 = new UnorderedAccessView(device, (Resource)(object)val7);
			DataStream val11 = default;
			device.ImmediateContext.MapSubresource(val6, (MapMode)2, (MapFlags)0, ref val11);
			for (int m = 0; m < list2.Count; m++)
			{
				if (list2[m] is uint)
				{
					val11.Write<uint>((uint)list2[m]);
				}
				else
				{
					val11.Write<Vector4>((Vector4)list2[m]);
				}
			}
			((Stream)(object)val11).Position = 0L;
			device.ImmediateContext.UnmapSubresource((Resource)(object)val6, 0);
			((CommonShaderStage<ComputeShader>)(object)device.ImmediateContext.ComputeShader).Set(shader);
			((CommonShaderStage)device.ImmediateContext.ComputeShader).SetShaderResource(0, val9);
			device.ImmediateContext.ComputeShader.SetUnorderedAccessViews(0, new UnorderedAccessView[1] { val10 });
			device.ImmediateContext.Dispatch(list2.Count, 1, 1);
			((CommonShaderStage<ComputeShader>)(object)device.ImmediateContext.ComputeShader).Set((ComputeShader)null);
			device.ImmediateContext.ComputeShader.SetUnorderedAccessViews(0, new UnorderedAccessView[2]);
			device.ImmediateContext.CopyResource((Resource)(object)val7, (Resource)(object)val8);
			device.ImmediateContext.MapSubresource(val8, (MapMode)1, (MapFlags)0, ref val11);
			for (int n = 0; n < list2.Count; n++)
			{
				Matrix4x3 val12 = val11.Read<Matrix4x3>();
				fbxLayerElementTangent.DirectArray.Add(val12.M11, val12.M21, val12.M31, 1.0);
				fbxLayerElementBinormal.DirectArray.Add(val12.M12, val12.M22, val12.M32, 1.0);
				fbxLayerElementNormal.DirectArray.Add(val12.M13, val12.M23, val12.M33, 1.0);
			}
			device.ImmediateContext.UnmapSubresource((Resource)(object)val8, 0);
			((DisposeBase)val9).Dispose();
			((DisposeBase)val10).Dispose();
			((DisposeBase)val7).Dispose();
			((DisposeBase)val6).Dispose();
			((DisposeBase)val8).Dispose();
			((DisposeBase)shader).Dispose();
		}
		reader.Position = indicesOffset + section.StartIndex * indexSize;
		for (int num15 = 0; num15 < section.PrimitiveCount; num15++)
		{
			fbxMesh.BeginPolygon(0);
			for (int num16 = 0; num16 < 3; num16++)
			{
				int index = (int)((indexSize == 2) ? reader.ReadUShort((Endian)0) : reader.ReadUInt((Endian)0));
				fbxMesh.AddPolygon(index);
			}
			fbxMesh.EndPolygon();
		}
		for (int num17 = 0; num17 < 15; num17++)
		{
			FbxLayer layer = fbxMesh.GetLayer(num17);
			if (layer == null)
			{
				fbxMesh.CreateLayer();
				layer = fbxMesh.GetLayer(num17);
			}
			if (num17 == 0)
			{
				if (fbxLayerElementNormal != null)
				{
					layer.SetNormals(fbxLayerElementNormal);
				}
				if (fbxLayerElementTangent != null)
				{
					layer.SetTangents(fbxLayerElementTangent);
				}
				if (fbxLayerElementBinormal != null)
				{
					layer.SetBinormals(fbxLayerElementBinormal);
				}
			}
			if (array[num17] != null)
			{
				layer.SetVertexColors(array[num17]);
			}
			if (array2[num17] != null)
			{
				layer.SetUVs(array2[num17]);
			}
		}
		fbxMesh.BuildMeshEdgeArray();
		geomConverter.ComputeEdgeSmoothingFromNormals(fbxMesh);
		fbxNode.SetNodeAttribute(fbxMesh);
		return fbxNode;
	}

	private void FBXAddNodeRecursively(List<FbxNode> nodes, FbxNode node)
	{
		if (node != null)
		{
			FBXAddNodeRecursively(nodes, node.GetParent());
			if (!nodes.Contains(node))
			{
				nodes.Add(node);
			}
		}
	}
}
