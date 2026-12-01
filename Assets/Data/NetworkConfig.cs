using UnityEngine;

[CreateAssetMenu]
public class NetworkConfig : ScriptableObject
{
    [SerializeField] private string _url = "https://maracuya.free.beeceptor.com";
    [SerializeField] private bool isOnline = true;
    [SerializeField] private string _name = "paquito";
    [SerializeField] private string _email = "paquito@";
    [SerializeField] private int _score;

    public class UserDTO
    {
        public string name;
        public string email;
    }
    public class ScoreDTO
    {
        public int score;
        public string email;
    }
    public class UserGameDTO
    {
        public int id;
        public string username;
        public string email;
        public int score;
    }
    
    public string apiURL
    {
        get{ return _url; }
    }

    public string Name
    {
        get{ return _name; }
        set{ _name = value; }
    }

    public bool IsOnline
    {
        get{ return isOnline; }
    }
    
    public string Email
    {
        get{ return _email; }
        set{ _email = value; }
    }
    
    public int Score
    {
        get{ return _score; }
        set{ _score = value; }
    }
}
