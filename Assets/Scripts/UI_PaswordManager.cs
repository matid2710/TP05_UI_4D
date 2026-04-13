using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UI_PaswordManager : MonoBehaviour
{
    public GameObject txtReslutadoContra;
    public TextMeshProUGUI txtReslutadoContraTexto;
    public TMP_InputField input_Password;


    // Start is called before the first frame update
    void Start()
    {
        txtReslutadoContra.SetActive(false);

    }


    public void ValidatePassword(){
        txtReslutadoContra.SetActive(true);
        txtReslutadoContraTexto.text = input_Password.text;
    }



}
