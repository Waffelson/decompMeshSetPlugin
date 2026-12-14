using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Permissions;
using System.Windows;
using System.Windows.Markup;
using Frosty.Core.Attributes;
using MeshSetPlugin;

[assembly: ComVisible(false)]
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
[assembly: Guid("4b612468-9b6a-4304-88a5-055c3575eb3d")]
[assembly: XmlnsDefinition("FrostyDeveloper", "FrostyEditor.Controls")]
[assembly: PluginDisplayName("MeshSet Editor")]
[assembly: PluginAuthor("GalaxyMan2015")]
[assembly: PluginVersion("1.0.1.0")]
[assembly: RegisterOptionsExtension(/*Could not decode attribute arguments.*/)]
[assembly: RegisterAssetDefinition("RigidMeshAsset", typeof(RigidMeshAssetDefinition))]
[assembly: RegisterAssetDefinition("SkinnedMeshAsset", typeof(SkinnedMeshAssetDefinition))]
[assembly: RegisterAssetDefinition("CompositeMeshAsset", typeof(CompositeMeshAssetDefinition))]
[assembly: RegisterCustomHandler(/*Could not decode attribute arguments.*/)]
[assembly: AssemblyCompany("MeshSetPlugin")]
[assembly: AssemblyConfiguration("Developer - Debug")]
[assembly: AssemblyCopyright("Copyright ©  2020")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0")]
[assembly: AssemblyProduct("MeshSetPlugin")]
[assembly: AssemblyTitle("MeshSetPlugin")]
[assembly: AssemblyVersion("1.0.0.0")]
