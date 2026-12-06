using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace DS
{
    [RequireComponent(typeof(ParticleSystem))]
    public class WorldNode : MonoBehaviour
    {
        /** This class is used to represent a node in the world map.
         * It can be used to represent a location, a point of interest, or any other type of node.
         * It can also be used to represent a connection between nodes.
         */

        [Header("Dependancies")]
        [SerializeField] protected ParticleSystem particleSystem;
        [SerializeField] protected int sceneID;
        [SerializeField] protected Scene scene;

        [Header("Node Information")]
        [SerializeField] protected int _nodeId;

        [Header("Connected Nodes")]
        [SerializeField] protected Dictionary<int, GameObject> connectedNodes = new();

        [Header("Connected Lines")]
        [Tooltip("List of lines connecting to other nodes")]
        [SerializeField] protected List<LineRenderer> connectedLines = new();
        [Tooltip("Dictionary mapping node IDs to their corresponding line renderers")]
        [SerializeField] protected Dictionary<int, LineRenderer> linesToNodes = new();
        [Tooltip("Material for the lines connecting nodes")]
        [SerializeField] private Material lineMaterial;
        private Vector3 lineOffset = new(0, -1, 0);
        
        [Min(1.0f)]
        [SerializeField] protected float _connectedNodeRange = 30.0f;


        protected virtual void Awake()
        {
            _nodeId = Random.Range(1000, 9999);

            particleSystem = GetComponent<ParticleSystem>();
            particleSystem.Stop();
        }

        protected virtual void Start()
        {
            scene = SceneManager.GetSceneByBuildIndex(sceneID);

            // Connects all Nodes in the Scene to this Node, regardless of distance
            foreach (var node in FindObjectsByType<WorldNode>())
            {
                if (node == this) continue;

                //float distance = Vector3.Distance(transform.position, node.transform.position);

                connectedNodes[node._nodeId] = node.gameObject;

                var line = new GameObject("Line_" + _nodeId + "_" + node._nodeId);
                connectedLines.Add(line.AddComponent<LineRenderer>());
                line.transform.SetParent(transform);

                var lineRenderer = line.GetComponent<LineRenderer>();
                lineRenderer.material = lineMaterial;
                lineRenderer.positionCount = 2;
                lineRenderer.SetPosition(0, transform.position);
                lineRenderer.SetPosition(1, node.transform.position);

            }
        }

        protected virtual void Update()
        {

        }

        protected virtual void FixedUpdate()
        {
            // Update the position of the lines to the connected nodes
            foreach (var line in connectedLines)
            {
                if (line.TryGetComponent<LineRenderer>(out var lineRenderer))
                {
                    int connectedNodeID = int.Parse(line.name.Split('_')[2]);
                    UpdateLinePosition(lineRenderer, connectedNodeID);
                }
            }
        }

        protected virtual void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.TryGetComponent<PlayerManager>(out var player))
            {
                Debug.Log("Collision detected with: " + player.name);
                particleSystem.Play();
            }
        }
        protected virtual void OnCollisionExit(Collision collision)
        {
            Debug.Log("Collision exited with: " + collision.gameObject.name);
            var other = collision.gameObject.GetComponent<PlayerManager>();
            if (other != null)
            {
                Debug.Log("Player left node: " + _nodeId);

                particleSystem.Stop();
            }
        }

        private void OnInteract()
        {
            StartCoroutine(WorldManager.Instance.LoadScenes(new int[] { scene.buildIndex }));
        }

        private void UpdateLinePosition(LineRenderer lineRenderer, int connectedNodeID)
        {
            lineRenderer.SetPosition(0, transform.position + lineOffset);
            lineRenderer.SetPosition(1, connectedNodes[connectedNodeID].transform.position + lineOffset);
        }

    }
}