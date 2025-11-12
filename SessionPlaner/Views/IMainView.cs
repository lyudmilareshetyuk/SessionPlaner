using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionPlaner.Views
{
    public interface IMainView
    {
        event EventHandler ShowTimeManagementRecommendationsRequested;
    }
}
