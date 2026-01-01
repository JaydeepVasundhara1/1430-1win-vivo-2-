using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ContactUsPanel : MonoBehaviour
{

    //public GameObject homePanel;

    public TMP_InputField[] inputFields;
    public GameObject ConfirmationScreen;
    public GameObject warningText;

    private void OnEnable()
    {
        ClearInputField();
    }

    // Start is called before the first frame update


    private void ClearInputField()
    {
        for (int i = 0; i < inputFields.Length; i++)
        {
            inputFields[i].text = "";

        }

        DeactivateWarningText();
    }

    public void OnClickSubmit()
    {
        int j = 0;
        for (int i = 0; i < inputFields.Length; i++)
        {
            if (inputFields[i].text != "")
            {
                j++;
            }
        }

        Debug.Log(j + " length.. " + inputFields.Length);

        if (j == inputFields.Length)
        {
            ConfirmationScreen.SetActive(true);
        }
        else
        {
            ActivateWarningText();
        }
    }

    public void ConfirmationScreenExitClick()
    {
        ConfirmationScreen.SetActive(false);
        ClearInputField();
    }


    private void ActivateWarningText()
    {
        warningText.SetActive(true);
        Invoke(nameof(DeactivateWarningText), 2f);
    }

    public void DeactivateWarningText()
    {
        warningText.SetActive(false);
    }

    //public void OnBackToHomeClick()
    //{
    //    SceneManager.LoadScene("Main");
    //}

}
