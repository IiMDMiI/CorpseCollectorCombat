using UnityEngine;
using TMPro;
public class HealthUI : MonoBehaviour
{
    [SerializeField] private Character _character;
    [SerializeField] private TMP_Text _health;
    private void Start()
    {
        _health.color = _character.Team == Team.Enemy ? Color.red : Color.green;
        _health.text = $"{_character.Stats.MaxHealth}";
        _character.WasDamaged += hp =>
        {
            _health.text = $"{hp}";
        };
    }

}
