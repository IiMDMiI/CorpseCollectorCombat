using System;
using UnityEngine;

public class AttackSpeedBuff : MonoBehaviour
{
    public void Cast()
    {

    }
}

public abstract class Spell
{
    private Camera _cam;
    private LayerMask _targetLayer;
    private LayerMask _groundLayer;
    private float _maxCastDistance = 100f;
    private Vector3 _screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);

    protected Spell(Camera cam, LayerMask targetLayer, LayerMask groundLayer, float maxCastDistance = 100f)
    {
        _cam = cam;
        _targetLayer = targetLayer;
        _groundLayer = groundLayer;
        _maxCastDistance = maxCastDistance;
    }

    public abstract void Cast();

    protected bool TryAcquireSingleTarget(out ISpellTarget target)
    {
        Ray ray = _cam.ScreenPointToRay(_screenCenter);

        if (Physics.Raycast(ray, out RaycastHit hit, _maxCastDistance, _targetLayer))
        {
            if (hit.collider.TryGetComponent(out ISpellTarget spellTarget))
            {
                target = spellTarget;
                return true;
            }
        }

        target = null;
        return false;
    }

    protected bool TryAcquireGroundPosition(out Vector3 groundPosition)
    {
        Ray ray = _cam.ScreenPointToRay(_screenCenter);

        if (Physics.Raycast(ray, out RaycastHit hit, _maxCastDistance, _groundLayer))
        {
            groundPosition = hit.point;
            return true;
        }

        groundPosition = ray.origin + ray.direction * _maxCastDistance;
        return false;
    }
}

public interface ISpellTarget
{

}