using UnityEngine;

/// <summary>
/// Generic Singleton base class voor MonoBehaviours.
/// Elke klasse die hiervan erft krijgt automatisch een Instance property.
/// Gebruik: public class MyManager : Singleton&lt;MyManager&gt;
/// </summary>
/// <typeparam name="T">Het type van de klasse die Singleton erft.</typeparam>
public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    /// <summary>De globaal toegankelijke instantie van dit type.</summary>
    public static T Instance { get; private set; }

    protected virtual void Awake()
    {
        // Vernietig duplicaten — er mag maar één instantie bestaan
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this as T;
    }
}
