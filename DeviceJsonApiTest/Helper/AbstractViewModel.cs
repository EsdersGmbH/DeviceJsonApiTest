using System.ComponentModel;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace DeviceJsonApiTest.Helper
{
    public class AbstractViewModel : INotifyPropertyChanged, IDisposable
    {
        protected virtual void FireEvent(object e)
        {
            EventHandler<object> handler = OnUserControlEvent;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        protected virtual void FireEventInvoke(object e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                FireEvent(e);
            });
        }

        public static event EventHandler<object> OnUserControlEvent;

        #region IDisposable
        /// <summary>
        /// Occurs when the instance is being disposed.
        /// </summary>
        public event EventHandler Disposed;

        /// <summary>
        /// When disposed, fire the Disposed event.
        /// </summary>
        public virtual void Dispose()
        {
            if (Disposed != null)
                Disposed(this, null);
        }
        #endregion // IDisposable

        #region INotifyPropertyChanged Members
        /// <summary>
        /// Wird ausgelöst, wenn ein Property dieses Objekts einen neuen Wert zugewiesen 
        /// bekommt.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Löst den Event aus.
        /// </summary>
        /// 
        /// <param name="propertyName">Property, dem ein neuer Wert zugewiesen wurde. </param>
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                var e = new PropertyChangedEventArgs(propertyName);
                handler(this, e);
            }
        }

        #endregion

        #region New INotifyPropertyChanged Implementation

        protected Dictionary<string, object> _propertyValues = new Dictionary<string, object>();
        protected Stack<string> _propertyChangedStack = new Stack<string>();

        /// <summary>
        /// Property accessor. Use this for observable properties.
        /// </summary>
        /// <typeparam name="T">Property type.</typeparam>
        /// <param name="propertyName">Property name.</param>
        /// <returns>Property value.</returns>
        protected T Get<T>([CallerMemberName] string propertyName = null)
        {
            if (_propertyValues.ContainsKey(propertyName))
                return (T)_propertyValues[propertyName];
            return default(T);
        }

        /// <summary>
        /// Property mutator.  Use this for observable properties.
        /// </summary>
        /// <typeparam name="T">Property type.</typeparam>
        /// <param name="iValue">Property value.</param>
        /// <param name="propertyName">Property name.</param>
        protected void Set<T>(T iValue, [CallerMemberName] string propertyName = null)
        {
            if (_propertyValues.ContainsKey(propertyName))
                if (iValue != null && iValue.Equals(_propertyValues[propertyName]))
                    return;
            _propertyValues[propertyName] = iValue;
            Changed(propertyName);
        }

        /// <summary>
        /// Fires property changed event.
        /// </summary>
        /// <typeparam name="T">Property type.</typeparam>
        /// <param name="expression">Expression containing property name, to avoid hardcoding it.</param>
        protected void Changed<T>(Expression<Func<T>> expression)
        {
            Changed(((MemberExpression)expression.Body).Member.Name);
        }

        /// <summary>
        /// Fires property changed event.
        /// </summary>
        /// <param name="propertyName">Property name.</param>
        protected virtual void Changed(string propertyName)
        {
            if (PropertyChanged != null)
            {
                // Use a stack to keep track of things to avoid any circular loop situation that might arise.
                if (_propertyChangedStack.Contains(propertyName))
                    return;

                _propertyChangedStack.Push(propertyName);
                try
                {
                    PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
                finally
                {
                    _propertyChangedStack.Pop();
                }
            }
        }
        #endregion
    }
}
