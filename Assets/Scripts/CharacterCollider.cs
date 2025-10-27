using UnityEngine;

public class CharacterCollider : MonoBehaviour, IDamageable
{
    [SerializeField] private Character _character;
    public Transform Transform => _character.Transform;

    public Transform[] AttackPoints => _character.AttackPoints;

    public Vector3 Velocity => _character.Velocity;

    public IDamageable Target => _character;

    public void TakeDamage(int damage) => _character.TakeDamage(damage);
}