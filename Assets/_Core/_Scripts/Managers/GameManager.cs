using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public void OnCollectableFinished()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
