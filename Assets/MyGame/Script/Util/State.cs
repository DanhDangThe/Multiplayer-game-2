using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class State<T> : MonoBehaviour
{
    public virtual void Enter(T owener) { }
    public virtual void Execute() { }
    public virtual void Exit() { }
}
