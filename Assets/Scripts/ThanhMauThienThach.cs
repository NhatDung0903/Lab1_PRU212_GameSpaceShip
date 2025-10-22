using UnityEngine;
using UnityEngine.UI;

public class ThanhMauThienThach : MonoBehaviour
{
    public Slider thanhMauSlider;

    public void capnhatthanhmau(float thanhmauhientai, float thanhmauToiDa)
    {
        thanhMauSlider.value = thanhmauhientai / thanhmauToiDa;
    }
}
