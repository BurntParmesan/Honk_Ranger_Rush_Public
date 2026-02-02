Shader "Custom/OcclusionMask"
{
    Properties
    {
    }

    SubShader
    {
        //New stuff
           Tags {}      
        
        Pass
        {
            ColorMask A // We do not want our mask to be visible
            ZWrite Off // We do not want to write to the depth buffer
            
            Stencil
            {
                Ref 1
                Comp always // always pass
                Pass Replace                 
            }
        }
    }
}

//Taken from: https://medium.com/@brunolorenz98/unity-3d-shaders-using-stencil-buffers-to-hide-and-reveal-6a80ccf559bf
//Reference: https://medium.com/@deaconline/the-basics-of-stencil-shaders-a888b2bd9bd4
//TODO Make it so the edges of the shading