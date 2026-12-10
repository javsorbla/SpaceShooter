using UnityEngine;
using UnityEngine.EventSystems;

public class MenuNavigation : MonoBehaviour
{
    [SerializeField] private GameObject firstSelected;

    private GameObject lastSelected;

    private void OnEnable()
    {
        lastSelected = firstSelected;
    }

    private void Update()
    {
        EventSystem eventSystem = EventSystem.current;

        if (eventSystem == null) return;

        GameObject current = eventSystem.currentSelectedGameObject;

        if (current != null && current.activeInHierarchy)
        {
            lastSelected = current;
            return;
        }

        if (lastSelected == null || !lastSelected.activeInHierarchy)
        {
            lastSelected = firstSelected;
        }

        eventSystem.SetSelectedGameObject(lastSelected);
    }
}