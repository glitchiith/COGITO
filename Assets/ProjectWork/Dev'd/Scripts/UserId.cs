using UnityEngine;

public class UserId : MonoBehaviour
{
    public string UserID {get;private set;}
    
    private void SetUserID(string ID){
        UserID = ID;
    }
}
