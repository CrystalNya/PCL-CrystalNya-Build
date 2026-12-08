using System.Windows.Markup;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class PageOtherAbout : MyPageRight, IComponentConnector
{
	public PageOtherAbout()
	{
		InitializeComponent();
		ItemAboutPcl.Info = $"CrystalNya Build V{ModBase.VersionBaseName}";
		Loaded += (_, _) => PanBack.ScrollToHome();
	}
}

