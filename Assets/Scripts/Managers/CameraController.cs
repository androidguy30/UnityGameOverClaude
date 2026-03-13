using UnityEngine;

namespace ClashGame.Managers
{
    public class CameraController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float panSpeed = 20f;
        [SerializeField] private float dragSpeed = 2f;

        [Header("Zoom")]
        [SerializeField] private float zoomSpeed = 5f;
        [SerializeField] private float minZoom = 5f;
        [SerializeField] private float maxZoom = 50f;

        [Header("Bounds")]
        [SerializeField] private float minX = -25f;
        [SerializeField] private float maxX = 25f;
        [SerializeField] private float minZ = -25f;
        [SerializeField] private float maxZ = 25f;

        [Header("Touch")]
        [SerializeField] private float pinchZoomSpeed = 0.1f;

        private Vector3 _dragOrigin;
        private bool _isDragging;
        private Camera _cam;

        private void Start()
        {
            _cam = GetComponent<Camera>();
            if (_cam == null)
                _cam = Camera.main;

            // Set initial camera position and rotation for isometric-like view
            transform.position = new Vector3(0, 20, -15);
            transform.rotation = Quaternion.Euler(55, 0, 0);
        }

        private void Update()
        {
            HandleKeyboardPan();
            HandleMouseDrag();
            HandleZoom();
            HandleTouchInput();
            ClampPosition();
        }

        private void HandleKeyboardPan()
        {
            Vector3 move = Vector3.zero;

            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
                move += Vector3.forward;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
                move += Vector3.back;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                move += Vector3.left;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                move += Vector3.right;

            transform.position += move.normalized * panSpeed * Time.deltaTime;
        }

        private void HandleMouseDrag()
        {
            if (Input.GetMouseButtonDown(2)) // Middle mouse button
            {
                _dragOrigin = Input.mousePosition;
                _isDragging = true;
            }

            if (Input.GetMouseButtonUp(2))
                _isDragging = false;

            if (_isDragging)
            {
                Vector3 diff = _dragOrigin - Input.mousePosition;
                Vector3 move = new Vector3(diff.x, 0, diff.y) * dragSpeed * Time.deltaTime;
                transform.position += move;
                _dragOrigin = Input.mousePosition;
            }
        }

        private void HandleZoom()
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.01f)
            {
                if (_cam.orthographic)
                {
                    _cam.orthographicSize -= scroll * zoomSpeed;
                    _cam.orthographicSize = Mathf.Clamp(_cam.orthographicSize, minZoom, maxZoom);
                }
                else
                {
                    Vector3 pos = transform.position;
                    pos += transform.forward * scroll * zoomSpeed * 5f;
                    pos.y = Mathf.Clamp(pos.y, minZoom, maxZoom);
                    transform.position = pos;
                }
            }
        }

        private void HandleTouchInput()
        {
            if (Input.touchCount == 2)
            {
                Touch touch0 = Input.GetTouch(0);
                Touch touch1 = Input.GetTouch(1);

                Vector2 prevPos0 = touch0.position - touch0.deltaPosition;
                Vector2 prevPos1 = touch1.position - touch1.deltaPosition;

                float prevDist = (prevPos0 - prevPos1).magnitude;
                float currentDist = (touch0.position - touch1.position).magnitude;
                float diff = prevDist - currentDist;

                if (_cam.orthographic)
                {
                    _cam.orthographicSize += diff * pinchZoomSpeed;
                    _cam.orthographicSize = Mathf.Clamp(_cam.orthographicSize, minZoom, maxZoom);
                }
            }
            else if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Moved)
                {
                    Vector3 move = new Vector3(-touch.deltaPosition.x, 0, -touch.deltaPosition.y) * dragSpeed * Time.deltaTime;
                    transform.position += move;
                }
            }
        }

        private void ClampPosition()
        {
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
            transform.position = pos;
        }
    }
}
