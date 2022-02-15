using System;
using UnityEngine.Events;

namespace Extensions
{
    public static class Extension
    {
        public static void SafeInvoke<T>(this Action<T> action, T value)
        {
            if (action != null)
            {
                action.Invoke(value);
            }
        }

        public static void SafeInvoke<T>(this UnityEvent<T> action, T value)
        {
            if (action != null)
            {
                action.Invoke(value);
            }
        }

        public static void SafeInvoke<T1, T2>(this Action<T1, T2> action, T1 value1, T2 value2)
        {
            if (action != null)
            {
                action.Invoke(value1, value2);
            }
        }

        public static void SafeInvoke(this Action action)
        {
            if (action != null)
            {
                action.Invoke();
            }
        }

        public static void SafeInvoke(this UnityEvent action)
        {
            if (action != null)
            {
                action.Invoke();
            }
        }

        public static T SafeInvoke<T>(this Func<T> func)
        {
            if(func != null)
            {
                return func.Invoke();
            }
            return default;
        }
    }
}

