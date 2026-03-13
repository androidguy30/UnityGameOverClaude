using UnityEngine;
using UnityEngine.UI;

namespace ClashGame.Utils
{
    public class HealthBar : MonoBehaviour
    {
        [SerializeField] private Image fillImage;
        [SerializeField] private Gradient colorGradient;
        [SerializeField] private Vector3 offset = new Vector3(0, 2f, 0);

        private Transform _target;
        private Camera _cam;

        public void Initialize(Transform target)
        {
            _target = target;
            _cam = Camera.main;
        }

        private void LateUpdate()
        {
            if (_target != null)
            {
                transform.position = _target.position + offset;
                if (_cam != null)
                    transform.LookAt(transform.position + _cam.transform.forward);
            }
        }

        public void UpdateHealth(float current, float max)
        {
            float pct = max > 0 ? current / max : 0;
            if (fillImage != null)
            {
                fillImage.fillAmount = pct;
                if (colorGradient != null)
                    fillImage.color = colorGradient.Evaluate(pct);
            }
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }
    }
}
