using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace InventoryManagement.UI
{
    /// <summary>
    /// Basit animasyon sürücüsü. Belirtilen süre boyunca, 0'dan 1'e ilerleyen
    /// yumuşatılmış bir değerle güncelleme metodunu çağırır.
    /// </summary>
    public class Animator : IDisposable
    {
        private readonly Timer _timer;
        private readonly Stopwatch _watch = new Stopwatch();
        private readonly int _duration;
        private readonly Action<float> _update;
        private Action _completed;

        public Animator(int durationMs, Action<float> update)
        {
            _duration = Math.Max(1, durationMs);
            _update = update;
            _timer = new Timer();
            _timer.Interval = 15;
            _timer.Tick += OnTick;
        }

        /// <summary>Animasyon bittiğinde çağrılacak metot.</summary>
        public Action Completed
        {
            get { return _completed; }
            set { _completed = value; }
        }

        public bool IsRunning
        {
            get { return _timer.Enabled; }
        }

        public void Start()
        {
            _watch.Restart();
            _timer.Start();
            _update(0f);
        }

        public void Stop()
        {
            _timer.Stop();
        }

        private void OnTick(object sender, EventArgs e)
        {
            float progress = Math.Min(1f, _watch.ElapsedMilliseconds / (float)_duration);
            _update(EaseOut(progress));

            if (progress >= 1f)
            {
                _timer.Stop();

                if (_completed != null)
                {
                    _completed();
                }
            }
        }

        /// <summary>Hızlı başlayıp yavaşlayarak biten yumuşatma eğrisi.</summary>
        public static float EaseOut(float t)
        {
            float inverse = 1f - t;
            return 1f - inverse * inverse * inverse;
        }

        public void Dispose()
        {
            _timer.Stop();
            _timer.Dispose();
        }
    }
}
