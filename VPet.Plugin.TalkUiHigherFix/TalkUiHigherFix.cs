using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using VPet_Simulator.Windows.Interface;

namespace VPet.Plugin.TalkUiHigherFix
{
    public class TalkUiHigherFix : MainPlugin {
		public TalkUiHigherFix(IMainWindow mainwin) : base(mainwin) {}
		public override string PluginName => "TalkUiHigherFix";

		public override void LoadPlugin() {
			Task.Run(async () =>
			{
				await Task.Delay(3000);//等待加载

				MW.Dispatcher.Invoke(() => {
					Window mainWindow = Application.Current.MainWindow;
					{
						UIElement ts = FindTargetDepObj(mainWindow, "TalkSelect") as UIElement;
						if(ts!=null)
							Panel.SetZIndex(ts, -1);
					}
					{
						UIElement tb = MW.TalkBoxCurr.This;
						if(tb!=null)
							Panel.SetZIndex(tb, -1);
					}
				});
			});
		}

		/// <summary>
		/// 寻找指定WPF对象
		/// </summary>
		/// <param name="parent">父</param>
		/// <param name="targetName">目标名</param>
		/// <returns></returns>
		private static DependencyObject FindTargetDepObj(DependencyObject parent,string targetName) {
			int num = VisualTreeHelper.GetChildrenCount(parent);
			for (int i = 0; i < num; i++) {
				DependencyObject child = VisualTreeHelper.GetChild(parent, i);

				if (child.GetType().Name == targetName) 
					return child;

				{
					DependencyObject result = FindTargetDepObj(child, targetName);
					if (result != null) return result;
				}
			}
			return null;
		}
	}
}
