using System;
using UnityEngine;
using UnityEngine.UI;

public class SelectionManager : MonoBehaviour
{
    public GameObject interaction_Info_UI;
    public float interactionDistance = 5f;
    private Text interaction_text;

    private void Start()
    {
        interaction_text = interaction_Info_UI.GetComponent<Text>();
        interaction_Info_UI.SetActive(false);
    }

    void Update()
    {
        interaction_Info_UI.SetActive(false); 

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            var interactable = hit.transform.GetComponent<InteractableObject>();
            if (interactable == null) return;

            float distance = Vector3.Distance(Camera.main.transform.position, hit.transform.position);
            if (distance > interactionDistance) return;

            interaction_text.text = interactable.GetItemName();
            interaction_Info_UI.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
            {
                interactable.Interact();
                interaction_Info_UI.SetActive(false);
            }
        }
    }
}
