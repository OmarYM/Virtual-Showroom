using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class form : MonoBehaviour
{
    private TMP_Dropdown sizeDropdown; 
    private TMP_Dropdown styleDropdown; 
    private TMP_Dropdown finishDropdown;
    private TMP_Dropdown.OptionData newOption1, newOption2, newOption3;
    public GameObject size;
    public GameObject style;
    public GameObject finish;
    public GameObject sizeLabel;

    public GameObject series, description, color, styleLabel, finishLabel;

    // Reset Form values
    void OnEnable() {
        series.GetComponent<TMP_InputField>().text = "";
        description.GetComponent<TMP_InputField>().text = "";
        color.GetComponent<TMP_InputField>().text = "";
        styleLabel.GetComponent<TMP_Text>().text = "Wood";
        styleDropdown.value = 0;
        sizeLabel.GetComponent<TMP_Text>().text = "20cm x 120cm";
        ChangeTileSizeOptions();
        finishLabel.GetComponent<TMP_Text>().text = "Matte";
        finishDropdown.value = 0;
        Debug.Log("enable");
    }

    void Awake() {
        sizeDropdown = size.GetComponent<TMP_Dropdown>();
        styleDropdown = style.GetComponent<TMP_Dropdown>();
        finishDropdown = finish.GetComponent<TMP_Dropdown>();
    }

    public void ChangeTileSizeOptions()
    {
        sizeDropdown.ClearOptions();
        sizeDropdown.interactable = true;
        Debug.Log(styleDropdown.value);
        if (styleDropdown.value == 1){
            StoneSizes();
        } 
        if (styleDropdown.value == 0){
            WoodSizes();
        }
    }
    private void WoodSizes()
    {
        newOption1 = new TMP_Dropdown.OptionData();
        newOption1.text = "20cm x 120cm";

        newOption2 = new TMP_Dropdown.OptionData();
        newOption2.text = "26cm x 200cm";

        sizeDropdown.options.Add(newOption1);
        sizeDropdown.options.Add(newOption2);

        sizeLabel.GetComponent<TMP_Text>().text = newOption1.text;

    }

    private void StoneSizes()
    {
        newOption1 = new TMP_Dropdown.OptionData();
        newOption1.text = "60cm x 120cm";

        newOption2 = new TMP_Dropdown.OptionData();
        newOption2.text = "120cm x 240cm";

        newOption3 = new TMP_Dropdown.OptionData();
        newOption3.text = "120cm x 270cm";

        sizeDropdown.options.Add(newOption1);
        sizeDropdown.options.Add(newOption2);
        sizeDropdown.options.Add(newOption3);

        sizeLabel.GetComponent<TMP_Text>().text = newOption1.text;
    }

}
