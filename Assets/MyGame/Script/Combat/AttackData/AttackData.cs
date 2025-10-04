using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "combat system/creat a new attack")]
public class AttackData : ScriptableObject
{
    [field: SerializeField] public string AniName { get; private set; }
    [field: SerializeField] public AttackHitbox HitboxTouse { get; private set; }
    [field: SerializeField] public float ImpactStartTime { get; private set; }
    [field: SerializeField] public float ImpacEndTime { get; private set; }
}
public enum AttackHitbox { leftHand, RightHand, leftFoot, rightFoot, sward }