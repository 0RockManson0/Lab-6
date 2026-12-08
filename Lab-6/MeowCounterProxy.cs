using System;

namespace Lab6
{
    /// <summary>
    /// Структурный шаблон «Прокси»: реализует тот же
    /// интерфейс, что и объект, и считает вызовы мяуканья.
    /// Сам объект при этом не изменяется.
    /// </summary>
    public class MeowCounterProxy : IMeowable
    {
        private readonly IMeowable _target;
        private int _count;

        /// <summary>Число перехваченных мяуканий.</summary>
        public int Count
        {
            get { return _count; }
        }

        /// <summary>
        /// Оборачивает мяукающий объект.
        /// </summary>
        /// <param name="target">Объект-получатель.</param>
        public MeowCounterProxy(IMeowable target)
        {
            if (target == null)
            {
                throw new ArgumentNullException(
                    nameof(target));
            }

            _target = target;
            _count = 0;
        }

        /// <summary>
        /// Передаёт вызов объекту и увеличивает счётчик.
        /// </summary>
        public void Meow()
        {
            _target.Meow();
            _count++;
        }

        /// <summary>
        /// Представление объекта вместе со счётчиком.
        /// </summary>
        /// <returns>Строка с числом мяуканий.</returns>
        public override string ToString()
        {
            return _target.ToString() +
                   " (мяуканий: " + _count + ")";
        }
    }
}