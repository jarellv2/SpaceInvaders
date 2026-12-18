using System.Collections.Generic;
using UnityEngine;

public abstract class Subject : MonoBehaviour
{
    private readonly List<Observer> _observers = new List<Observer>();

    public void Attach(Observer observer)
    {
        if (observer != null && !_observers.Contains(observer))
        {
            _observers.Add(observer);
            observer.Notify(this);
        }
    }

    public void Detach(Observer observer)
    {
        if (observer != null)
        {
            _observers.Remove(observer);
        }
    }

    protected void NotifyObservers()
    {
        for (int i = 0; i < _observers.Count; i++)
        {
            if (_observers[i] != null)
            {
                _observers[i].Notify(this);
            }
        }
    }
}