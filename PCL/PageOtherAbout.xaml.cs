using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class PageOtherAbout : MyPageRight, IComponentConnector
{
	private new bool IsLoaded;

	public PageOtherAbout()
	{
		Loaded += PageOtherAbout_Loaded;
		IsLoaded = false;
		InitializeComponent();
		WireEvents();
	}

	private void PageOtherAbout_Loaded(object sender, RoutedEventArgs e)
	{
		PanBack.ScrollToHome();
		if (!IsLoaded)
		{
			IsLoaded = true;
			ItemAboutPcl.Info = ItemAboutPcl.Info.Replace("%VERSION%", ModBase.VersionBaseName).Replace("%VERSIONCODE%", Conversions.ToString(ModBase.VersionCode)).Replace("%BRANCH%", Conversions.ToString(50));
		}
	}

	[CompilerGenerated]
	private void WireEvents()
	{
		if (PCL.My.MyProject.IsDesignMode)
		{
			return;
		}
	}

	}

