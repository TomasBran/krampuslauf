using System.Collections.Generic;
using UnityEngine;

// Gestiona diferentes pools en los que guardar objetos que no se están usando pero van a usarse en el futuro.
public class PrefabPool : MonoBehaviour
{
    // Para cada prefab hay una pila en la que se guardan sus copias. Estas están "apagadas" esperando a ser utilizadas de nuevo
    private Dictionary<GameObject, Stack<GameObject>> _free =
        new Dictionary<GameObject, Stack<GameObject>>();

    // Para cada copia hay un prefab desd eel que fue creada. Es necesario para saber a que pool debe volver la copia
    private Dictionary<GameObject, GameObject> _prefabOff =
        new Dictionary<GameObject, GameObject>();

    /// <summary>
    /// Da una copia del prefab indicado colocada en la posicion y transform, tambien indicados mediante parametros, y la "enciende".
    /// Si no hubiera una copia disponible, crea una nueva.
    /// </summary>
    /// <param name="prefab"></param>
    /// <param name="position"></param>
    /// <param name="parent"></param>
    /// <returns></returns>
    public GameObject Get(GameObject prefab, Vector3 position, Transform parent)
    {
        // TryGetValue busca la clave indicada en el primer parametro y, si existe, devuelve su valor en la variable out
        if (_free.TryGetValue(prefab, out Stack<GameObject> stack) && stack.Count > 0)
        {
            // Pop saca el primer elemento de la pila
            GameObject instance = stack.Pop();
            instance.transform.SetParent(parent);
            instance.transform.position = position;

            // Se activa una vez inicializada
            instance.SetActive(true);
            return instance;
        }

        // Si no hay ninguna copia libre, se crea una y se apunta de que prefab es
        GameObject created = Instantiate(prefab, position, Quaternion.identity, parent);
        _prefabOff.Add(created, prefab);
        return created;
    }

    public GameObject Get(
        GameObject prefab,
        Vector3 position,
        Transform parent,
        Quaternion rotation
    )
    {
        // TryGetValue busca la clave indicada en el primer parametro y, si existe, devuelve su valor en la variable out
        if (_free.TryGetValue(prefab, out Stack<GameObject> stack) && stack.Count > 0)
        {
            // Pop saca el primer elemento de la pila
            GameObject instance = stack.Pop();
            instance.transform.SetParent(parent);
            instance.transform.position = position;
            instance.transform.rotation = rotation;

            // Se activa una vez inicializada
            instance.SetActive(true);
            return instance;
        }

        // Si no hay ninguna copia libre, se crea una y se apunta de que prefab es
        GameObject created = Instantiate(prefab, position, Quaternion.identity, parent);
        _prefabOff.Add(created, prefab);
        return created;
    }

    /// <summary>
    /// Precalienta el objeto, es decir lo crea y lo agrega directamente a la pool de objetos desactivados para que se pueda recuperar futuramente con un Get
    /// </summary>
    /// <param name="prefab"></param>
    /// <returns></returns>
    public GameObject Prewarm(GameObject prefab)
    {
        // Crea un copia para el precalentado y la desactiva
        GameObject created = Instantiate(prefab, Vector3.zero, Quaternion.identity, transform);
        _prefabOff.Add(created, prefab);
        Release(created);
        return created;
    }

    public void Prewarm(GameObject prefab, int copies)
    {
        for (int i = 0; i < copies; i++)
        {
            // Crea un copia para el precalentado y la desactiva
            GameObject created = Instantiate(prefab, Vector3.zero, Quaternion.identity, transform);
            _prefabOff.Add(created, prefab);
            Release(created);
        }
    }

    public void Release(GameObject instance)
    {
        instance.SetActive(false);

        // Cambiamos su padre al objeto del PrefabPool (el objeto que tiene este componente)
        instance.transform.SetParent(transform);

        GameObject prefab = _prefabOff[instance];

        // Si es la primera vez que se devuelve una copia de este prefab, se crea un nuevo stack con el prefab.
        if (!_free.ContainsKey(prefab))
        {
            _free.Add(prefab, new Stack<GameObject>());
        }

        // Push pone el objeto en la pila
        _free[prefab].Push(instance);
    }

    public void Release(GameObject instance, bool ignoreParent)
    {
        instance.SetActive(false);

        // Cambiamos su padre al objeto del PrefabPool (el objeto que tiene este componente)
        if (!ignoreParent)
            instance.transform.SetParent(transform);

        GameObject prefab = _prefabOff[instance];

        // Si es la primera vez que se devuelve una copia de este prefab, se crea un nuevo stack con el prefab.
        if (!_free.ContainsKey(prefab))
        {
            _free.Add(prefab, new Stack<GameObject>());
        }

        // Push pone el objeto en la pila
        _free[prefab].Push(instance);
    }

    /// <summary>
    /// Limpia todos los objetos creados por la pool y vacía sus colecciones.
    /// Destruye tanto las copias activas como las que están esperando en las pilas.
    /// </summary>
    public void Clear()
    {
        // Destruimos todas las copias registradas en la pool
        foreach (GameObject instance in _prefabOff.Keys)
        {
            if (instance != null)
                Destroy(instance);
        }

        // Vaciamos las colecciones para empezar una partida nueva
        _free.Clear();
        _prefabOff.Clear();
    }
}
