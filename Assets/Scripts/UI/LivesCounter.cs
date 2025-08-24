using UnityEngine;
using UnityEngine.Events;

public class LivesCounter : MonoBehaviour
{
    [SerializeField] float livesImageSize = 40; //This is what you need to scale the image to make another life is - for me right now its 40
    [SerializeField] int maxNumOfLives;
    private int currentNumOfLives;

    private RectTransform rect;

    [Tooltip("This is called when the player is out of lives (im really just writing this tooltip bc it makes me feel special)")]
    public UnityEvent outOfLives;

    public int NumOfLives //setter and getter for numOfLives
    {
        get => currentNumOfLives;
        private set
        {
            if (NumOfLives <= 1) //if numOfLives is less than or equal to 1 invoke unity event (when lives is 1 then no more hearts)
            {
                outOfLives?.Invoke();
            }
            currentNumOfLives = Mathf.Clamp(value, 0, maxNumOfLives);
            AdjustImageWidth();
        }
    }


    void Awake()
    {
        rect = transform as RectTransform;
        currentNumOfLives = maxNumOfLives;
        AdjustImageWidth();
    }

    private void AdjustImageWidth() //Sets the number of lives on the UI
    {
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, NumOfLives * livesImageSize);
    }

    public void AddLife(int num = 1) //Default value is 1, but can be overriden if there is a parameter
    {
        NumOfLives += 1;
    }
    public void RemoveLife(int num = 1)
    {
        NumOfLives -= 1;
    }
}
