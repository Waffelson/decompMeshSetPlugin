using System;
using System.Windows;
using System.Windows.Controls;
using Frosty.Core;
using Frosty.Core.Controls;
using FrostySdk.Managers;

namespace MeshSetPlugin.Editors;

[TemplatePart(Name = "PART_Popup", Type = typeof(ComboBox))]
[TemplatePart(Name = "PART_MoreOptionsButton", Type = typeof(Button))]
[TemplatePart(Name = "PART_ClearButton", Type = typeof(Button))]
[TemplatePart(Name = "PART_DataExplorer", Type = typeof(FrostyDataExplorer))]
public class FrostySkeletonControl : Control
{
	private const string PART_Popup = "PART_Popup";

	private const string PART_DataExplorer = "PART_DataExplorer";

	private const string PART_MoreOptionsButton = "PART_MoreOptionsButton";

	private const string PART_ClearButton = "PART_ClearButton";

	public static readonly DependencyProperty ResultProperty;

	public static readonly DependencyProperty SelectedItemProperty;

	private ComboBox popupComboBox;

	private FrostyDataExplorer dataExplorer;

	private Button moreOptionsButton;

	private Button clearButton;

	public string Result
	{
		get
		{
			return (string)GetValue(ResultProperty);
		}
		set
		{
			SetValue(ResultProperty, value);
		}
	}

	public EbxAssetEntry SelectedItem
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (EbxAssetEntry)GetValue(SelectedItemProperty);
		}
		set
		{
			SetValue(SelectedItemProperty, value);
		}
	}

	static FrostySkeletonControl()
	{
		ResultProperty = DependencyProperty.Register("Result", typeof(string), typeof(FrostySkeletonControl), new FrameworkPropertyMetadata(""));
		SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(EbxAssetEntry), typeof(FrostySkeletonControl), new FrameworkPropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FrostySkeletonControl), new FrameworkPropertyMetadata(typeof(FrostySkeletonControl)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		popupComboBox = GetTemplateChild("PART_Popup") as ComboBox;
		moreOptionsButton = GetTemplateChild("PART_MoreOptionsButton") as Button;
		clearButton = GetTemplateChild("PART_ClearButton") as Button;
		popupComboBox.DropDownOpened += Popup_DropDownOpened;
		moreOptionsButton.Click += OptionsButton_Click;
		clearButton.Click += ClearButton_Click;
		SelectedItem = App.AssetManager.GetEbxEntry(Result);
	}

	private void ClearButton_Click(object sender, RoutedEventArgs e)
	{
		Result = "";
		SelectedItem = null;
	}

	private void Popup_DropDownOpened(object sender, EventArgs e)
	{
		object obj = popupComboBox.Template.FindName("PART_DataExplorer", popupComboBox);
		dataExplorer = (FrostyDataExplorer)((obj is FrostyDataExplorer) ? obj : null);
		dataExplorer.ItemsSource = App.AssetManager.EnumerateEbx("SkeletonAsset", false, false, true, "");
		dataExplorer.SelectionChanged += DataExplorer_SelectionChanged;
	}

	private void DataExplorer_SelectionChanged(object sender, RoutedEventArgs e)
	{
		AssetEntry selectedAsset = dataExplorer.SelectedAsset;
		if (selectedAsset != null)
		{
			popupComboBox.IsDropDownOpen = false;
			Result = selectedAsset.Name;
			SelectedItem = (EbxAssetEntry)(object)((selectedAsset is EbxAssetEntry) ? selectedAsset : null);
		}
	}

	private void OptionsButton_Click(object sender, RoutedEventArgs e)
	{
		popupComboBox.IsDropDownOpen = true;
	}
}
