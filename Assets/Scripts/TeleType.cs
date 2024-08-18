using UnityEngine;
using System.Collections;


namespace TMPro.Examples
{

    public class TeleType : MonoBehaviour
    {
        private string[] lines;
        public TextAsset mfile;
        int i;
        private TMP_Text m_textMeshPro;


        void Awake()
        {
            m_textMeshPro = GetComponent<TMP_Text>();
            PlayerPrefs.GetInt("facts");
        }

        IEnumerator Start()
        {
            lines = mfile.text.Split('\n');
            i = PlayerPrefs.GetInt("facts");
            while (i < 54)
            {
                m_textMeshPro.text = lines[i];
                yield return new WaitForSeconds(3.0f);
                m_textMeshPro.text = lines[i];
               // Debug.Log(lines[i]);
                i++;
                if (i > 52) { i = 0; }
                PlayerPrefs.SetInt("facts", i);
            }
        }
    }
}