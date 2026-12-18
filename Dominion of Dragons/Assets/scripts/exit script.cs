using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class exitscript : MonoBehaviour
{
    public PlayerInput controler_input;
    private CONTROLLER input2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        input2 = new CONTROLLER();
        input2.Player.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (input2.Player.exit_game.triggered == true)
        {
            Application.Quit();

        }

        if (input2.Player.respawn.triggered == true)
        {
            SceneManager.LoadScene("game");
        }
    }
}
