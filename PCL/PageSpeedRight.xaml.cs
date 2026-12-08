using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class PageSpeedRight : MyPageRight, IComponentConnector
{

	public PageSpeedRight()
	{
		Loaded += (object a0, RoutedEventArgs a1) =>
		{
			Init();
		};
		InitializeComponent();
		WireEvents();
	}

	private void Init()
	{
		PanBack.ScrollToHome();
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

