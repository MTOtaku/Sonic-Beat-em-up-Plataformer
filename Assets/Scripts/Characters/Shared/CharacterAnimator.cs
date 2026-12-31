using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Characters.Shared {
    public class CharacterAnimator : MonoBehaviour {
        [SerializeField] private Animator animator;
        [SerializeField] private CharacterAnimations defaultAnimations;

        public CharacterAnimations Animations { get; private set; }

        private PlayableGraph graph;
        private AnimationPlayableOutput output;
        private AnimationClipPlayable current;
        private AnimationClip currentClip;
        private AnimationClip nextClip;
        private bool isPaused;

        private void Awake(){
            Animations = defaultAnimations;

            // O controller fica no prefab só pra editar os clipes na janela Animation.
            // No jogo, quem toca as animações é o grafo abaixo.
            animator.runtimeAnimatorController = null;

            graph = PlayableGraph.Create($"{name} Animation");
            graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            output = AnimationPlayableOutput.Create(graph, "Animation", animator);
            graph.Play();
        }

        private void OnDestroy(){
            if (graph.IsValid())
                graph.Destroy();
        }

        private void Update(){
            if (nextClip == null || !current.IsValid()) {
                return;
            }

            if (current.GetTime() < currentClip.length) {
                return;
            }

            AnimationClip clip = nextClip;
            nextClip = null;
            StartClip(clip);
        }

        public void Play(AnimationClip clip, AnimationClip then = null){
            if (clip == null) {
                Debug.LogWarning($"{name} tentou tocar uma animação vazia", this);
                return;
            }

            nextClip = then;
            StartClip(clip);
        }

        public void Play(string clipName){
            if (Animations.TryGetClip(clipName, out AnimationClip clip))
                Play(clip);
            else
                Debug.LogWarning($"{name} não tem a animação '{clipName}' na ficha (nem padrão, nem extra)", this);
        }

        public void SetAnimations(CharacterAnimations animations){
            Animations = animations != null ? animations : defaultAnimations;
        }

        private void StartClip(AnimationClip clip){
            // O problema de fazer assim por codigo pra deixar mais facil de montar  é que o WriteDefaults não se ativa pois está sendo via playables e não animator
            // logo a solução é so ativar manualmente o Write Defaults
            animator.WriteDefaultValues();
            if (current.IsValid())
                current.Destroy();

            current = AnimationClipPlayable.Create(graph, clip);
            current.SetSpeed(isPaused ? 0 : 1);
            output.SetSourcePlayable(current);
            currentClip = clip;
        }

        public void SetPaused(bool paused){
            isPaused = paused;

            if (current.IsValid())
                current.SetSpeed(paused ? 0 : 1);
        }
    }
}