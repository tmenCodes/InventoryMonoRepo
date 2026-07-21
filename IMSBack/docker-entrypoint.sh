#!/bin/sh
set -e

if [ -n "$ConnectionStrings__IMSConnectionString" ]; then
    ./efbundle-ims --connection "$ConnectionStrings__IMSConnectionString"
else
    echo "WARNING: ConnectionStrings__IMSConnectionString not set, skipping IMSDbContext migrations." >&2
fi

if [ -n "$ConnectionStrings__IMSProjectionsConnectionString" ]; then
    ./efbundle-projections --connection "$ConnectionStrings__IMSProjectionsConnectionString"
else
    echo "WARNING: ConnectionStrings__IMSProjectionsConnectionString not set, skipping IMSDbProjectionsContext migrations." >&2
fi

exec dotnet IMS.API.dll
