using System;
using System.Collections.Generic;
using Frosty.Core.Screens;
using Frosty.Core.Viewport;
using Frosty.Core.Viewport.DXUT;
using FrostySdk.Managers;
using MeshSetPlugin.Render;
using MeshSetPlugin.Resources;
using SharpDX;

namespace MeshSetPlugin.Screens;

public class MultiMeshPreviewScreen : DeferredRenderScreen2
{
	private List<MeshAndPreviewContainer> renderMeshes = new List<MeshAndPreviewContainer>();

	private List<LightRenderInstance> renderLights = new List<LightRenderInstance>();

	private int currentMeshId = 0;

	private int currentLightId = 0;

	private Queue<RenderAction> renderTasks = new Queue<RenderAction>();

	private MeshRenderAnim anim;

	private bool oneTimeAction = true;

	public int CurrentLOD { get; set; }

	public bool IsLoading { get; set; }

	public MeshSet GetMesh(int meshId)
	{
		if (meshId >= renderMeshes.Count)
		{
			return null;
		}
		return renderMeshes[meshId].Mesh;
	}

	public int AddMesh(MeshSet mesh, MeshMaterialCollection materials, Matrix transform, MeshRenderSkeleton skeleton = null)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int meshId = currentMeshId;
		renderTasks.Enqueue((RenderCreateState state) =>
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			if (skeleton == null)
			{
				skeleton = new MeshRenderSkeleton();
			}
			IsLoading = true;
			MeshRenderMesh inPreview = new MeshRenderMesh(state, mesh, materials, skeleton);
			renderMeshes.Add(new MeshAndPreviewContainer(meshId, mesh, inPreview, transform, materials));
			IsLoading = false;
		});
		return currentMeshId++;
	}

	public int AddLight(LightRenderType type, Matrix transform, Vector3 color, float intensity, float attenuationRadius, float sphereRadius)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		renderLights.Add(new LightRenderInstance
		{
			Type = type,
			Transform = transform,
			Color = color,
			Intensity = intensity,
			AttenuationRadius = attenuationRadius,
			SphereRadius = sphereRadius,
			LightId = currentLightId
		});
		return currentLightId++;
	}

	public void ModifyLight(int lightId, Matrix transform, Vector3 color, float intensity, float attenuationRadius, float sphereRadius)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		int num = renderLights.FindIndex((LightRenderInstance inst) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return inst.LightId == lightId;
		});
		if (num != -1)
		{
			renderLights[num] = new LightRenderInstance
			{
				Type = renderLights[lightId].Type,
				Transform = transform,
				Color = color,
				Intensity = intensity,
				AttenuationRadius = attenuationRadius,
				SphereRadius = sphereRadius,
				LightId = renderLights[num].LightId
			};
		}
	}

	public void RemoveMesh(int meshId)
	{
		renderTasks.Enqueue((RenderCreateState state) =>
		{
			MeshAndPreviewContainer meshAndPreviewContainer = renderMeshes.Find((MeshAndPreviewContainer a) => a.MeshId == meshId);
			if (meshAndPreviewContainer != null)
			{
				meshAndPreviewContainer.Preview.Dispose();
				renderMeshes.Remove(meshAndPreviewContainer);
			}
		});
	}

	public void RemoveLight(int lightId)
	{
		int num = renderLights.FindIndex((LightRenderInstance inst) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return inst.LightId == lightId;
		});
		if (num != -1)
		{
			renderLights.RemoveAt(num);
		}
	}

	public void ClearMeshes(bool clearAll = false)
	{
		renderTasks.Enqueue((RenderCreateState state) =>
		{
			MeshAndPreviewContainer item = renderMeshes[0];
			renderMeshes.Clear();
			if (!clearAll)
			{
				renderMeshes.Add(item);
			}
		});
		if (clearAll)
		{
			currentMeshId = 0;
		}
	}

	public void ClearLights()
	{
		renderLights.Clear();
	}

	public void LoadMaterials(int meshId, MeshMaterialCollection inMaterials)
	{
		renderTasks.Enqueue((RenderCreateState state) =>
		{
			MeshAndPreviewContainer meshAndPreviewContainer = renderMeshes.Find((MeshAndPreviewContainer a) => a.MeshId == meshId);
			meshAndPreviewContainer.Preview.SetMaterials(((DeferredRenderScreen2)this).RenderCreateState, inMaterials);
		});
	}

	public void SetTransform(int meshId, Matrix transform)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		renderTasks.Enqueue((RenderCreateState state) =>
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			MeshAndPreviewContainer meshAndPreviewContainer = renderMeshes.Find((MeshAndPreviewContainer a) => a.MeshId == meshId);
			meshAndPreviewContainer.Transform = transform;
		});
	}

	public void SetMeshSectionSelected(int meshId, int lodId, int sectionId, bool newSelected)
	{
		MeshAndPreviewContainer meshAndPreviewContainer = renderMeshes.Find((MeshAndPreviewContainer a) => a.MeshId == meshId);
		meshAndPreviewContainer.Preview.GetLod(lodId).GetSection(sectionId).IsSelected = newSelected;
	}

	public void SetMeshSectionVisible(int meshId, int lodId, int sectionId, bool newVisible)
	{
		MeshAndPreviewContainer meshAndPreviewContainer = renderMeshes.Find((MeshAndPreviewContainer a) => a.MeshId == meshId);
		meshAndPreviewContainer.Preview.GetLod(lodId).GetSection(sectionId).IsVisible = newVisible;
	}

	public void SetDistantLightProbeTexture(EbxAssetEntry entry)
	{
		renderTasks.Enqueue((RenderCreateState state) =>
		{
			((DeferredRenderScreen2)this).DistantLightProbe = ((entry != null) ? state.TextureLibrary.LoadTextureAsset(entry.Guid, true) : null);
		});
	}

	public void SetLookupTableTexture(EbxAssetEntry entry)
	{
		renderTasks.Enqueue((RenderCreateState state) =>
		{
			((DeferredRenderScreen2)this).LookupTable = ((entry != null) ? state.TextureLibrary.LoadTextureAsset(entry.Guid, false) : null);
		});
	}

	public void SetAnimation(MeshRenderAnim inAnim)
	{
		anim = inAnim;
	}

	public void SetTexture(string name, string paramName, EbxAssetEntry texture)
	{
	}

	public void SetTexture(string name, int sectionId, string paramName, EbxAssetEntry texture, int uvChannel = 0)
	{
	}

	public override void CreateBuffers()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (base.camera == null)
		{
			base.camera = (BaseCamera)new FirstPersonCamera();
			base.camera.SetViewParams(new Vector3(0f, 1.5f, 4f), new Vector3(0f, 0f, 0f));
		}
		((DeferredRenderScreen2)this).CreateBuffers();
	}

	public override void DisposeBuffers()
	{
		foreach (MeshAndPreviewContainer renderMesh in renderMeshes)
		{
			renderMesh.Preview?.Dispose();
		}
		renderMeshes.Clear();
		((DeferredRenderScreen2)this).DisposeBuffers();
	}

	public override void Closed()
	{
		((Screen)this).Closed();
	}

	public override void Update(double timestep)
	{
		((DeferredRenderScreen2)this).Update(timestep);
		if (anim == null)
		{
			return;
		}
		anim.Update(timestep);
		foreach (MeshAndPreviewContainer renderMesh in renderMeshes)
		{
			foreach (MeshRenderSection section in renderMesh.Preview.GetLod(CurrentLOD).Sections)
			{
				anim.UpdateSkeleton(section.Skeleton);
			}
		}
	}

	public override void Render()
	{
		while (renderTasks.Count > 0)
		{
			RenderAction renderAction = renderTasks.Dequeue();
			renderAction(((DeferredRenderScreen2)this).RenderCreateState);
		}
		if (renderMeshes.Count > 0 && oneTimeAction)
		{
			CenterView();
			oneTimeAction = false;
		}
		((DeferredRenderScreen2)this).Render();
	}

	public override List<MeshRenderInstance> CollectMeshInstances()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		List<MeshRenderInstance> list = new List<MeshRenderInstance>();
		foreach (MeshAndPreviewContainer renderMesh in renderMeshes)
		{
			MeshRenderLod lod = renderMesh.Preview.GetLod(CurrentLOD);
			MeshRenderInstance item = new MeshRenderInstance
			{
				RenderMesh = (MeshRenderBase)(object)lod,
				Transform = renderMesh.Transform
			};
			list.Add(item);
		}
		return list;
	}

	public override List<LightRenderInstance> CollectLightInstances()
	{
		return renderLights;
	}

	public override void CharTyped(char ch)
	{
		((Screen)this).CharTyped(ch);
		if (ch == 'f')
		{
			CenterView();
		}
	}

	public void CenterView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		BoundingBox val = ((DeferredRenderScreen2)this).CalcWorldBoundingBox();
		BaseCamera camera = base.camera;
		ModelViewerCamera val2 = (ModelViewerCamera)(object)((camera is ModelViewerCamera) ? camera : null);
		Vector3 val3;
		if (val2 != null)
		{
			((BaseCamera)val2).Reset();
			val2.SetLookAtPt(val.Minimum + (val.Maximum - val.Minimum) * 0.5f);
			val2.SetEyePt(val.Minimum + (val.Maximum - val.Minimum) * 0.5f + Vector3.UnitY);
			val3 = val.Maximum - val.Minimum;
			val2.SetRadius(val3.Length() * 1f);
			return;
		}
		BaseCamera camera2 = base.camera;
		FirstPersonCamera val4 = (FirstPersonCamera)(object)((camera2 is FirstPersonCamera) ? camera2 : null);
		if (val4 != null)
		{
			Vector3 val5 = val.Minimum + (val.Maximum - val.Minimum) * 0.5f;
			float num = Math.Abs(val.Maximum.Y - val.Minimum.Y) / 1.25f;
			val3 = val.Maximum - val.Minimum;
			Vector3 val6 = val5 + new Vector3(0f, num, val3.Length() * 0.9f);
			if (val6.Y < 0.5f)
			{
				val6.Y = 0.5f;
			}
			((BaseCamera)val4).SetViewParams(val6, val5);
		}
	}

	protected override BoundingBox CalcWorldBoundingBox()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		BoundingBox val = default;
		int num = 0;
		foreach (MeshAndPreviewContainer renderMesh in renderMeshes)
		{
			BoundingBox bounds = renderMesh.Preview.Bounds;
			bounds.Minimum = (bounds.Minimum + renderMesh.Transform.TranslationVector) * new Vector3(-1f, 1f, 1f);
			bounds.Maximum = (bounds.Maximum + renderMesh.Transform.TranslationVector) * new Vector3(-1f, 1f, 1f);
			float x = bounds.Minimum.X;
			bounds.Minimum.X = bounds.Maximum.X;
			bounds.Maximum.X = x;
			val = ((num++ != 0) ? BoundingBox.Merge(val, bounds) : bounds);
		}
		return val;
	}
}
