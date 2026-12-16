using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Reflection;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
namespace GeneXus.Programs.distributedcryptographylib {
   [Serializable]
   public class SdtTimeVaultProcessor : GxUserType, IGxExternalObject
   {
      public SdtTimeVaultProcessor( )
      {
         /* Constructor for serialization */
      }

      public SdtTimeVaultProcessor( IGxContext context )
      {
         this.context = context;
         initialize();
      }

      private static Hashtable mapper;
      public override string JsonMap( string value )
      {
         if ( mapper == null )
         {
            mapper = new Hashtable();
         }
         return (string)mapper[value]; ;
      }

      public string createaddress( string gxTp_ownerPubKeyHex ,
                                   string gxTp_memberPubKeysJson ,
                                   long gxTp_unixTime ,
                                   string gxTp_secretBase64 ,
                                   string gxTp_networkType )
      {
         string returncreateaddress;
         if ( DistributedCryptographyLib_TimeVaultProcessor_externalReference == null )
         {
            DistributedCryptographyLib_TimeVaultProcessor_externalReference = new DistricutedCryptographyLib.TimeVaultProcessor();
         }
         returncreateaddress = "";
         returncreateaddress = (string)(DistributedCryptographyLib_TimeVaultProcessor_externalReference.CreateAddress(gxTp_ownerPubKeyHex, gxTp_memberPubKeysJson, gxTp_unixTime, gxTp_secretBase64, gxTp_networkType));
         return returncreateaddress ;
      }

      public string buildspend( string gxTp_inputsJson ,
                                string gxTp_sendTo ,
                                string gxTp_feeBtc ,
                                bool gxTp_asOwner ,
                                bool gxTp_estimateOnly ,
                                string gxTp_networkType )
      {
         string returnbuildspend;
         if ( DistributedCryptographyLib_TimeVaultProcessor_externalReference == null )
         {
            DistributedCryptographyLib_TimeVaultProcessor_externalReference = new DistricutedCryptographyLib.TimeVaultProcessor();
         }
         returnbuildspend = "";
         returnbuildspend = (string)(DistributedCryptographyLib_TimeVaultProcessor_externalReference.BuildSpend(gxTp_inputsJson, gxTp_sendTo, gxTp_feeBtc, gxTp_asOwner, gxTp_estimateOnly, gxTp_networkType));
         return returnbuildspend ;
      }

      public string buildspendwithruby( string gxTp_device ,
                                        string gxTp_inputsJson ,
                                        string gxTp_sendTo ,
                                        string gxTp_feeBtc ,
                                        bool gxTp_asOwner ,
                                        string gxTp_networkType )
      {
         string returnbuildspendwithruby;
         if ( DistributedCryptographyLib_TimeVaultProcessor_externalReference == null )
         {
            DistributedCryptographyLib_TimeVaultProcessor_externalReference = new DistricutedCryptographyLib.TimeVaultProcessor();
         }
         returnbuildspendwithruby = "";
         returnbuildspendwithruby = (string)(DistributedCryptographyLib_TimeVaultProcessor_externalReference.BuildSpendWithRuby(gxTp_device, gxTp_inputsJson, gxTp_sendTo, gxTp_feeBtc, gxTp_asOwner, gxTp_networkType));
         return returnbuildspendwithruby ;
      }

      public Object ExternalInstance
      {
         get {
            if ( DistributedCryptographyLib_TimeVaultProcessor_externalReference == null )
            {
               DistributedCryptographyLib_TimeVaultProcessor_externalReference = new DistricutedCryptographyLib.TimeVaultProcessor();
            }
            return DistributedCryptographyLib_TimeVaultProcessor_externalReference ;
         }

         set {
            DistributedCryptographyLib_TimeVaultProcessor_externalReference = (DistricutedCryptographyLib.TimeVaultProcessor)(value);
         }

      }

      [XmlIgnore]
      private static GXTypeInfo _typeProps;
      protected override GXTypeInfo TypeInfo
      {
         get {
            return _typeProps ;
         }

         set {
            _typeProps = value ;
         }

      }

      public void initialize( )
      {
         return  ;
      }

      protected DistricutedCryptographyLib.TimeVaultProcessor DistributedCryptographyLib_TimeVaultProcessor_externalReference=null ;
   }

}
