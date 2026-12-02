using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// Lightweight modal information panel (research terminal, analyzer). Opening registers a GameManager modal
    /// (gameplay input off, cursor free); closing via the Close button, Enter/Space (selected button) or Esc
    /// (GameManager closes the top modal) always runs the same close path exactly once.
    /// </summary>
    public class ResearchPanelUI : MonoBehaviour
    {
        public GameObject root;
        public TMP_Text headerText;
        public TMP_Text titleText;
        public TMP_Text bodyText;
        public Button closeButton;
        [Tooltip("Optional secondary action (e.g. START REPAIR).")]
        public Button actionButton;
        public TMP_Text actionLabel;
        Action onAction;

        string openKey;
        Action onClosed;
        public bool IsOpen => openKey != null;
        public string OpenKey => openKey;
        public int CloseCount { get; private set; }

        void Awake()
        {
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            if (actionButton != null) { actionButton.onClick.AddListener(InvokeAction); actionButton.gameObject.SetActive(false); }
            if (root != null) root.SetActive(false);
        }

        void OnEnable() { GameplayEvents.ModalChanged += OnModalChanged; }
        void OnDisable() { GameplayEvents.ModalChanged -= OnModalChanged; }

        void OnDestroy() { if (closeButton != null) closeButton.onClick.RemoveListener(Close); if (actionButton != null) actionButton.onClick.RemoveListener(InvokeAction); }

        void InvokeAction() { var a = onAction; if (a == null || !IsOpen) return; onAction = null; if (actionButton != null) actionButton.gameObject.SetActive(false); a(); }

        /// <summary>Show with an extra action button (label + callback). The action runs once, then the button hides.</summary>
        public bool ShowWithAction(string key, string header, string title, string body, string label, Action action, Action closed = null)
        {
            if (!Show(key, header, title, body, closed)) return false;
            onAction = action;
            if (actionButton != null)
            {
                actionButton.gameObject.SetActive(action != null);
                if (actionLabel != null) actionLabel.text = label;
                if (action != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(actionButton.gameObject);
            }
            return true;
        }

        public bool ActionAvailable => IsOpen && onAction != null;

        /// <summary>Opens the panel as modal 'key'. Returns false if a panel is already open.</summary>
        public bool Show(string key, string header, string title, string body, Action closed = null)
        {
            if (IsOpen || string.IsNullOrEmpty(key)) return false;
            openKey = key; onClosed = closed;
            if (headerText != null) headerText.text = header;
            if (titleText != null) titleText.text = title;
            if (bodyText != null) bodyText.text = body;
            if (root != null) root.SetActive(true);
            var gm = GameManager.Instance;
            if (gm != null) gm.OpenModal(key);
            else { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            if (closeButton != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(closeButton.gameObject);
            return true;
        }

        /// <summary>Updates the body text of the open panel (e.g. live analysis progress).</summary>
        public void SetBody(string body) { if (IsOpen && bodyText != null) bodyText.text = body; }

        /// <summary>Close button / Enter / Space.</summary>
        public void Close()
        {
            if (!IsOpen) return;
            var gm = GameManager.Instance;
            if (gm != null && gm.IsModalOpenFor(openKey)) gm.CloseModal(openKey);   // raises ModalChanged -> Finish
            else Finish();
        }

        void OnModalChanged(string key, bool open)
        {
            if (!open && key == openKey) Finish();          // Esc path (GameManager closed it) or Close()
        }

        void Finish()
        {
            if (!IsOpen) return;
            openKey = null; onAction = null;
            if (actionButton != null) actionButton.gameObject.SetActive(false);
            if (root != null) root.SetActive(false);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            CloseCount++;
            var cb = onClosed; onClosed = null;
            cb?.Invoke();
        }
    }
}
