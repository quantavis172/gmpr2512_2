using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;



public class SwitchToScene02 : MonoBehaviour
{

    Button _bigButton;
    //public UnityEngine.UI.Button changeButton;
    //public int number;



    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        _bigButton = root.Q<Button>("bigButton");
        

        if(_bigButton != null)
        {
            _bigButton.clicked += OpenScene02;
        }







    }
    private void OnDisable()
    {
        if(_bigButton != null)
        {
            _bigButton.clicked -= OpenScene02;
        }
    }

    void OpenScene02()
    {
        Debug.Log("Button Clicked");
        SceneManager.LoadScene("SpaceInvader");
    }



}
