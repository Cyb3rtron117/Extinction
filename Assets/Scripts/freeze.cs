using UnityEngine;

public class freeze : MonoBehaviour
{
    private bool frozen = false;

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))
        {
            frozen = !frozen;
            Freezer(frozen);
        }
    }
    private void Freezer(bool check)
    {
        if(check)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
    }
}
