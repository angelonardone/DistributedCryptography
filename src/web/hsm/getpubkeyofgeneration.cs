using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using com.genexus;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.WebControls;
using GeneXus.Http;
using GeneXus.Procedure;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Threading;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
namespace GeneXus.Programs.hsm {
   public class getpubkeyofgeneration : GXProcedure
   {
      public getpubkeyofgeneration( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public getpubkeyofgeneration( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( short aP0_index ,
                           int aP1_generation ,
                           out string aP2_pubKey ,
                           out int aP3_usedGeneration ,
                           out string aP4_error )
      {
         this.AV8index = aP0_index;
         this.AV11generation = aP1_generation;
         this.AV13pubKey = "" ;
         this.AV14usedGeneration = 0 ;
         this.AV10error = "" ;
         initialize();
         ExecuteImpl();
         aP2_pubKey=this.AV13pubKey;
         aP3_usedGeneration=this.AV14usedGeneration;
         aP4_error=this.AV10error;
      }

      public string executeUdp( short aP0_index ,
                                int aP1_generation ,
                                out string aP2_pubKey ,
                                out int aP3_usedGeneration )
      {
         execute(aP0_index, aP1_generation, out aP2_pubKey, out aP3_usedGeneration, out aP4_error);
         return AV10error ;
      }

      public void executeSubmit( short aP0_index ,
                                 int aP1_generation ,
                                 out string aP2_pubKey ,
                                 out int aP3_usedGeneration ,
                                 out string aP4_error )
      {
         this.AV8index = aP0_index;
         this.AV11generation = aP1_generation;
         this.AV13pubKey = "" ;
         this.AV14usedGeneration = 0 ;
         this.AV10error = "" ;
         SubmitImpl();
         aP2_pubKey=this.AV13pubKey;
         aP3_usedGeneration=this.AV14usedGeneration;
         aP4_error=this.AV10error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_char1 = AV9credentials;
         new GeneXus.Programs.hsm.getcredentials(context ).execute( out  GXt_char1) ;
         AV9credentials = GXt_char1;
         AV13pubKey = AV12HsmManager.getpublickeyofgeneration(AV9credentials, AV8index, AV11generation);
         AV14usedGeneration = AV12HsmManager.getlastgeneration();
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV13pubKey)) )
         {
            AV10error = AV12HsmManager.getlasterror();
         }
         cleanup();
      }

      public override void cleanup( )
      {
         CloseCursors();
         if ( IsMain )
         {
            context.CloseConnections();
         }
         ExitApp();
      }

      public override void initialize( )
      {
         AV13pubKey = "";
         AV10error = "";
         AV9credentials = "";
         GXt_char1 = "";
         AV12HsmManager = new GeneXus.Programs.hsm.SdtHsmManager(context);
         /* GeneXus formulas. */
      }

      private short AV8index ;
      private int AV11generation ;
      private int AV14usedGeneration ;
      private string AV13pubKey ;
      private string AV10error ;
      private string AV9credentials ;
      private string GXt_char1 ;
      private GeneXus.Programs.hsm.SdtHsmManager AV12HsmManager ;
      private string aP2_pubKey ;
      private int aP3_usedGeneration ;
      private string aP4_error ;
   }

}
