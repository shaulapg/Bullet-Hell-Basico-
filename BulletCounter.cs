using UnityEngine;
using TMPro;

public class BulletCounter : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI BulletText;

    void Update()
    {
        int activeBullets = 0;

        foreach(var Bullet in BulletPool.Instance._bulletPool){
            if(Bullet.gameObject.activeSelf)
                activeBullets++;
        }
        BulletText.text = $"Bullets: {activeBullets}\n";
    }
}
