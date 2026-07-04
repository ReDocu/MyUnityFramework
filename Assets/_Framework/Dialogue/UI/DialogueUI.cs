using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Dialogue.UI
{
    /// <summary>
    /// Presentation view for an active conversation: shows the AI line or the player's choice buttons,
    /// plus Next/Quit controls, by reacting to <see cref="PlayerConversant.OnConversationUpdated"/>.
    /// Ported from RPG-master's GameDev.tv <c>DialogueUI</c>.
    /// <para>
    /// Modernized: resolves the <see cref="PlayerConversant"/> via a serialized reference or
    /// <see cref="Object.FindAnyObjectByType{T}()"/> instead of a hard-coded "Player" tag; subscribes in
    /// <see cref="OnEnable"/> and unsubscribes in <see cref="OnDisable"/>/<see cref="OnDestroy"/> for a
    /// correct lifecycle; and toggles a dedicated <c>_root</c> panel rather than deactivating its own
    /// GameObject, so the subscription survives while the conversation is idle. Choice text reads the
    /// <see cref="DialogueNode.Text"/> auto-property.
    /// </para>
    /// </summary>
    public class DialogueUI : MonoBehaviour
    {
        [Tooltip("The conversation driver to present; resolved via FindAnyObjectByType when left empty.")]
        [SerializeField] private PlayerConversant _playerConversant;

        [Tooltip("Panel toggled with the conversation's active state (kept separate from this component's GameObject).")]
        [SerializeField] private GameObject _root;

        [SerializeField] private TMP_Text _conversantName;
        [SerializeField] private TMP_Text _aiText;

        [Tooltip("Container shown while the AI is speaking (hidden while the player is choosing).")]
        [SerializeField] private GameObject _aiResponseRoot;

        [SerializeField] private Button _nextButton;
        [SerializeField] private Button _quitButton;

        [Tooltip("Parent that player-choice buttons are instantiated under.")]
        [SerializeField] private Transform _choiceRoot;

        [Tooltip("Prefab instantiated per choice; needs a TMP_Text and a Button in its hierarchy.")]
        [SerializeField] private GameObject _choicePrefab;

        private void Awake()
        {
            if (_playerConversant == null) _playerConversant = FindAnyObjectByType<PlayerConversant>();
            if (_nextButton != null) _nextButton.onClick.AddListener(OnNextClicked);
            if (_quitButton != null) _quitButton.onClick.AddListener(OnQuitClicked);
        }

        private void OnEnable()
        {
            if (_playerConversant != null) _playerConversant.OnConversationUpdated += UpdateUI;
            UpdateUI();
        }

        private void OnDisable()
        {
            if (_playerConversant != null) _playerConversant.OnConversationUpdated -= UpdateUI;
        }

        private void OnDestroy()
        {
            if (_nextButton != null) _nextButton.onClick.RemoveListener(OnNextClicked);
            if (_quitButton != null) _quitButton.onClick.RemoveListener(OnQuitClicked);
        }

        private void OnNextClicked()
        {
            if (_playerConversant != null) _playerConversant.Next();
        }

        private void OnQuitClicked()
        {
            if (_playerConversant != null) _playerConversant.Quit();
        }

        private void UpdateUI()
        {
            if (_playerConversant == null) return;

            bool active = _playerConversant.IsActive();
            if (_root != null) _root.SetActive(active);
            if (!active) return;

            if (_conversantName != null) _conversantName.text = _playerConversant.GetCurrentConversantName();

            bool choosing = _playerConversant.IsChoosing();
            if (_aiResponseRoot != null) _aiResponseRoot.SetActive(!choosing);
            if (_choiceRoot != null) _choiceRoot.gameObject.SetActive(choosing);

            if (choosing)
            {
                BuildChoiceList();
            }
            else
            {
                if (_aiText != null) _aiText.text = _playerConversant.GetText();
                if (_nextButton != null) _nextButton.gameObject.SetActive(_playerConversant.HasNext());
            }
        }

        private void BuildChoiceList()
        {
            if (_choiceRoot == null || _choicePrefab == null) return;

            foreach (Transform child in _choiceRoot)
            {
                Destroy(child.gameObject);
            }

            foreach (DialogueNode choice in _playerConversant.GetChoices())
            {
                GameObject choiceInstance = Instantiate(_choicePrefab, _choiceRoot);

                TMP_Text text = choiceInstance.GetComponentInChildren<TMP_Text>();
                if (text != null) text.text = choice.Text;

                Button button = choiceInstance.GetComponentInChildren<Button>();
                if (button != null)
                {
                    DialogueNode captured = choice; // capture per-iteration for the closure
                    button.onClick.AddListener(() => _playerConversant.SelectChoice(captured));
                }
            }
        }
    }
}
