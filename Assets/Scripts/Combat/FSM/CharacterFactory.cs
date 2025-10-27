using System.Collections.Generic;
using UnityEngine;

public class CharacterFactory : MonoBehaviour
{
    [SerializeField] private List<Character> _enemyTeamPrefabs;
    [SerializeField] private List<Character> _playerTeamPrefabs;
    [SerializeField] private Transform _enemySpawnPoint;
    [SerializeField] private Transform _playerSpawnPoint;
    [SerializeField] private Material _enemyMaterial;

    private Dictionary<Team, List<Character>> _characters = new Dictionary<Team, List<Character>>()
    {
        {Team.Player, new List<Character>()},
        {Team.Enemy, new List<Character>()},
    };
    public List<Character> GetTeam(Team teamName) => _characters[teamName];
    public void StartCombat()
    {
        SpawnTeam(Team.Player);
        SpawnTeam(Team.Enemy);
    }

    void Start()
    {
        StartCombat();
    }
    private void SpawnTeam(Team team)
    {
        var spawnPoint = _playerSpawnPoint;
        var prefabs = _playerTeamPrefabs;
        if (team == Team.Enemy)
        {
            spawnPoint = _enemySpawnPoint;
            prefabs = _enemyTeamPrefabs;
        }

        for (int i = 0; i < prefabs.Count; i++)
        {
            SpawnCharacter(team, spawnPoint.position + Vector3.right * 3 * i, prefabs[i]);
        }
    }

    private void SpawnCharacter(Team team, Vector3 pos, Character prefab)
    {      
        var character = Instantiate(prefab, pos, Quaternion.identity);
        character.Init(team, this);
        character.GetComponentInChildren<MyAnimator>().Init();
        _characters[team].Add(character);
        character.Died += RemoveCharacter;
        if(team == Team.Enemy)
        {
            var renderers = character.GetComponentsInChildren<Renderer>();
            foreach (var r in renderers)
                r.material = _enemyMaterial;
            
        }
    }

    private void RemoveCharacter(Character character)
    {
        character.Died -= RemoveCharacter;
        _characters[character.Team].Remove(character);
        Destroy(character.gameObject);
    }
}