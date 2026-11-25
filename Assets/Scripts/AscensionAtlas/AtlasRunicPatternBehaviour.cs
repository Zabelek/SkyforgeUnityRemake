using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class AtlasRunicPatternBehaviour : MonoBehaviour
{
    #region Variables
    [Tooltip("Container Transform for the center atlas node of this group")]
    [SerializeField] private Transform _centerSlot;
    [Tooltip("Container Transform for all the node connections of this group")]
    [SerializeField] private Transform _connections;
    private List<AtlasNodeBehaviour> _nodes;
    #endregion

    #region Mono
    protected virtual void Awake()
    {
        var nodes = GetComponentsInChildren<AtlasNodeBehaviour>();
        _nodes = new();
        foreach (var node in nodes)
        {
            node.IsInRunicPattern = true;
            _nodes.Add(node);
            node.OnActivation += CheckActivation;
        }
        var centerNode = _centerSlot.GetComponentInChildren<AtlasNodeBehaviour>();
        if (centerNode != null)
        {
            centerNode.IsRunicPatternCenter = true;
        }
        var connections = GetComponentsInChildren<AtlasPatternConnectionBehaviour>();
        foreach (var connection in connections)
        {
            connection.CheckDisplay();
        }
    }
    private void OnDestroy()
    {
        foreach(var node in _nodes)
        {
            node.OnActivation -= CheckActivation;
        }
    }
    #endregion

    #region Methods
    public void CheckActivation(object sender, EventArgs e)
    {
        var connections = GetComponentsInChildren<AtlasPatternConnectionBehaviour>();
        foreach(var connection in connections)
        {
            connection.CheckActivated();
        }
    }
    public void SetSmallDisplay(bool small)
    {
        if(small)
        {
            _connections.gameObject.SetActive(true);
        }
        else
        {
            _connections.gameObject.SetActive(false);
        }
    }
    #endregion
}
