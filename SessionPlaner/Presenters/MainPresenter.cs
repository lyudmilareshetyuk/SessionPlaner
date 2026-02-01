using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SessionPlaner.Views;
using SessionPlaner.Models;

namespace SessionPlaner.Presenters
{
    public class MainPresenter
    {
        private readonly IMainView _view;
        private readonly IMainModel _model; // если используется

        public MainPresenter(IMainView view, IMainModel model)
        {
            _view = view;
            _model = model;

            // Подписываемся на событие из View
            _view.ShowTimeManagementRecommendationsRequested += OnShowTimeManagementRecommendationsRequested;
        }

        private void OnShowTimeManagementRecommendationsRequested(object sender, EventArgs e)
        {
            // Формируем текст рекомендаций
            string message = "Рекомендации для подготовки к сессии:\n\n" +
                             "1. 📅 **Планируйте заранее**\n" +
                             "   Начинайте готовиться за 2–3 недели до сессии. Это позволит равномерно распределить нагрузку и избежать стресса в последние дни.\n\n" +
                             "2. ⏱️ **Используйте технику Pomodoro**\n" +
                             "   Работайте по 25 минут, затем делайте 5-минутный перерыв. После 4 циклов — длинный перерыв (15–30 мин). Это повышает концентрацию и снижает усталость.\n\n" +
                             "3. 📊 **Отслеживайте прогресс**\n" +
                             "   Используйте раздел ..Аналитика.. чтобы отслеживать прогресс. Это мотивирует!\n\n";

            string caption = "Рекомендации по тайм-менеджменту";

            // Показываем сообщение. Так как MessageBox.Show — это UI-операция,
            // и она не требует взаимодействия с моделью, мы можем вызвать его здесь.
            // Если вы хотите полностью отделить UI, можно создать интерфейс IMessageBoxService.
            MessageBox.Show(_view as Form, message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

}
