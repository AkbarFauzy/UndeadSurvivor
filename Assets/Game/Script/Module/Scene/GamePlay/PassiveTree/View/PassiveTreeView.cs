using System.Collections.Generic;
using System.Linq;
using Agate.MVC.Base;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Roguelike.Module.PassiveTree
{
    public class PassiveTreeView : ObjectView<IPassiveTreeModel>
    {
        private static readonly Color TakenColor = new Color(0.95f, 0.75f, 0.3f);
        private static readonly Color LockedColor = new Color(0.3f, 0.27f, 0.51f);

        public PassiveTreeScriptableObject Tree;

        [SerializeField] private Button _openButton;
        [SerializeField] private TextMeshProUGUI _openText;
        [SerializeField] private GameObject _panel;
        [SerializeField] private RectTransform _linkParent;
        [SerializeField] private RectTransform _nodeParent;
        [SerializeField] private Image _linkPrefab;
        [SerializeField] private PassiveNodeView _nodePrefab;
        [SerializeField] private TextMeshProUGUI _pointsText;
        [SerializeField] private TextMeshProUGUI _detailName;
        [SerializeField] private TextMeshProUGUI _detailText;
        [SerializeField] private Button _takeButton;
        [SerializeField] private TextMeshProUGUI _takeText;
        [SerializeField] private Button _closeButton;

        private readonly Dictionary<PassiveNode, PassiveNodeView> _nodes = new Dictionary<PassiveNode, PassiveNodeView>();
        private readonly List<(Image Line, PassiveNode From, PassiveNode To)> _links = new List<(Image, PassiveNode, PassiveNode)>();
        private UnityAction _onToggle;
        private UnityAction<PassiveNode> _onSelectNode;

        public void SetCallbacks(UnityAction onToggle, UnityAction onClose, UnityAction<PassiveNode> onSelectNode, UnityAction onTake)
        {
            _onToggle = onToggle;
            _onSelectNode = onSelectNode;
            _openButton.onClick.AddListener(onToggle);
            _closeButton.onClick.AddListener(onClose);
            _takeButton.onClick.AddListener(onTake);
        }

        protected override void InitRenderModel(IPassiveTreeModel model)
        {
            foreach (var node in model.Nodes)
            {
                PassiveNode clicked = node;
                PassiveNodeView nodeView = Instantiate(_nodePrefab, _nodeParent);
                nodeView.Init(node, GetSize(node.Type), () => _onSelectNode?.Invoke(clicked));
                _nodes.Add(node, nodeView);

                foreach (var id in node.Links)
                {
                    PassiveNode target = model.Nodes.First(other => other.Id == id);
                    _links.Add((CreateLine(node.Position, target.Position), node, target));
                }
            }
        }

        protected override void UpdateRenderModel(IPassiveTreeModel model)
        {
            string key = Application.isMobilePlatform ? "" : " [T]";
            _openText.text = (model.Points > 0 ? $"Passives: {model.Points}" : "Passives") + key;
            _openText.color = model.Points > 0 ? TakenColor : Color.white;
            _panel.SetActive(model.IsOpen);
            if (!model.IsOpen) return;

            _pointsText.text = model.Points == 1 ? "1 point to spend" : $"{model.Points} points to spend";

            foreach (var pair in _nodes)
            {
                pair.Value.SetState(GetState(model, pair.Key), pair.Key == model.Selected);
            }
            foreach (var link in _links)
            {
                bool isTaken = model.IsTaken(link.From) && model.IsTaken(link.To);
                link.Line.color = isTaken ? TakenColor : LockedColor;
            }
            ShowDetails(model);
        }

        private void ShowDetails(IPassiveTreeModel model)
        {
            PassiveNode node = model.Selected;
            _takeButton.interactable = model.CanTake(node);
            if (node == null)
            {
                _detailName.text = "Passive tree";
                _detailText.text = "Each level gives one point. Pick a node to see what it does, then take it. You can only take nodes connected to one you own.";
                _takeText.text = "Take";
                return;
            }

            _detailName.text = node.Name;
            _detailText.text = node.Type == PassiveNodeType.Start
                ? "Your tree grows from here."
                : string.Join("\n", node.Modifiers.Select(modifier => modifier.GetDescription()));
            if (model.IsTaken(node)) _takeText.text = "Taken";
            else if (!model.IsReachable(node)) _takeText.text = "Not connected";
            else if (model.Points == 0) _takeText.text = "No points";
            else _takeText.text = "Take";
        }

        private static PassiveNodeState GetState(IPassiveTreeModel model, PassiveNode node)
        {
            if (model.IsTaken(node)) return PassiveNodeState.Taken;
            return model.IsReachable(node) ? PassiveNodeState.Reachable : PassiveNodeState.Locked;
        }

        private static float GetSize(PassiveNodeType type)
        {
            switch (type)
            {
                case PassiveNodeType.Start: return 96f;
                case PassiveNodeType.Notable: return 96f;
                case PassiveNodeType.Keystone: return 128f;
                default: return 64f;
            }
        }

        private Image CreateLine(Vector2 from, Vector2 to)
        {
            Image line = Instantiate(_linkPrefab, _linkParent);
            Vector2 direction = to - from;
            line.rectTransform.anchoredPosition = (from + to) / 2f;
            line.rectTransform.sizeDelta = new Vector2(direction.magnitude, 8f);
            line.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            return line;
        }

        private void Update()
        {
            // Hidden while cards, the pause menu or a result are on screen.
            _openButton.gameObject.SetActive(Time.timeScale > 0f);

            if (Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame) _onToggle?.Invoke();
        }
    }
}
