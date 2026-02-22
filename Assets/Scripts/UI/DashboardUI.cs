using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class DashboardUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TMP_Text welcomeText;
    [SerializeField] private Button logoutButton;
    [SerializeField] private Button inventoryButton; // NUEVO: Botón para abrir inventario

    private void Start()
    {
        string currentUser = PlayerPrefs.GetString("CurrentUser", "Usuario");
        welcomeText.text = "Welcome, " + currentUser;

        // Configurar botones
        logoutButton.onClick.AddListener(OnLogoutButtonClicked);

        // NUEVO: Conectar botón de inventario
        if (inventoryButton != null)
        {
            inventoryButton.onClick.AddListener(OnInventoryButtonClicked);
        }
    }

    private void OnLogoutButtonClicked()
    {
        PlayerPrefs.DeleteKey("CurrentUser");
        SceneManager.LoadScene("LoginScene");
    }

    // NUEVO: Método para abrir la escena de inventario
    private void OnInventoryButtonClicked()
    {
        SceneManager.LoadScene("InventoryScene");
    }
}
